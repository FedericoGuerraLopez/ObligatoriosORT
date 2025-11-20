using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class VisitaServicio(
    IRepoVisita repo,
    IFechaHoraServicio fechaHora,
    IUsuarioServicio usuarioServicio,
    IAtraccionServicio atraccionServicio,
    IPuntuacionServicio puntuacionServicio)
    : IVisitaServicio
{
    public Guid CrearVisita(Guid usuarioId, Guid atraccionId)
    {
        if(!usuarioServicio.ExisteUsuario(usuarioId))
        {
            throw new KeyNotFoundException("Usuario no encontrado");
        }

        if(!atraccionServicio.ExisteAtraccion(atraccionId))
        {
            throw new KeyNotFoundException("Atracción no encontrada");
        }

        Atraccion? atraccion = atraccionServicio.ObtenerAtraccion(atraccionId);
        Usuario usuario = usuarioServicio.ObtenerUsuarioPorID(usuarioId);

        if(atraccionServicio.TieneIncidenciasActivas(atraccionId))
        {
            throw new InvalidOperationException("La atracción tiene incidencias activas y no admite ingresos.");
        }

        if(atraccion.AforoActual >= atraccion.CapacidadMaxima)
        {
            throw new InvalidOperationException("Aforo completo: no se permite el ingreso a la atracción.");
        }

        DateTime ahora = fechaHora.ObtenerAhora();
        RolVisitante? rolVisitante = usuario.Roles
            .OfType<RolVisitante>()
            .FirstOrDefault();

        if(rolVisitante != null && rolVisitante.FechaNacimiento != default)
        {
            DateTime hoy = fechaHora.ObtenerAhora().Date;
            var edad = hoy.Year - rolVisitante.FechaNacimiento.Year
                                - (hoy < rolVisitante.FechaNacimiento.AddYears(hoy.Year -
                                                                               rolVisitante.FechaNacimiento.Year)
                                    ? 1
                                    : 0);

            if(edad < atraccion.EdadMinima)
            {
                throw new InvalidOperationException("El visitante no cumple con la edad mínima de la atracción.");
            }
        }

        if(repo.ExisteVisitaActiva(usuarioId, atraccionId))
        {
            throw new InvalidOperationException("El visitante ya está dentro de la atracción.");
        }

        usuarioServicio.TieneTicketValidoParaAtraccion(usuarioId, atraccionId);

        var puntosGanados = puntuacionServicio.OtorgarPuntos(atraccion, usuario);

        var visita = new Visita
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            AtraccionId = atraccionId,
            FechaVisita = ahora
        };
        visita.Puntuacion = puntosGanados;

        usuario.Visitas.Add(visita);
        atraccion.AforoActual += 1;
        var visitaId = repo.Crear(visita);
        try
        {
            puntuacionServicio.RegistrarEvento(
                usuarioId,
                origen: "Visita",
                detalle: atraccion.Nombre,
                puntos: puntosGanados,
                estrategiaNombre: puntuacionServicio.ObtenerEstrategiaActiva().Nombre);
        }
        catch
        {
        }

        return visitaId;
    }

    public Visita ObtenerVisita(Guid id)
    {
        Visita? v = repo.ObtenerPorId(id);
        if(v == null)
        {
            throw new KeyNotFoundException("Visita no encontrada");
        }

        return v;
    }

    public List<Visita> ObtenerVisitasPorUsuario(Guid usuarioId)
    {
        if(!usuarioServicio.ExisteUsuario(usuarioId))
        {
            throw new KeyNotFoundException("Usuario no encontrado");
        }

        return repo.ObtenerPorUsuario(usuarioId);
    }

    public List<Reporte> ReporteUsoAtracciones(DateTime desde, DateTime hasta)
    {
        if(hasta < desde)
        {
            throw new ArgumentException("'hasta' no puede ser menor que 'desde'.");
        }

        List<Visita> visitas = repo.ObtenerEntre(desde, hasta);

        var conteos = visitas
            .GroupBy(v => v.AtraccionId)
            .Select(g => new { AtraccionId = g.Key, Cantidad = g.Count() })
            .OrderByDescending(x => x.Cantidad)
            .ToList();

        var reportes = new List<Reporte>();

        foreach(var c in conteos)
        {
            if(c.AtraccionId == null)
            {
                reportes.Add(new Reporte
                {
                    AtraccionId = Guid.Empty,
                    NombreAtraccion = "(Atracción eliminada)",
                    CantidadVisitas = c.Cantidad
                });
                continue;
            }

            Atraccion? atr = atraccionServicio.ObtenerAtraccion(c.AtraccionId.Value);
            var nombre = atr?.Nombre ?? "(Atracción no disponible)";

            reportes.Add(new Reporte
            {
                AtraccionId = c.AtraccionId.Value,
                NombreAtraccion = nombre,
                CantidadVisitas = c.Cantidad
            });
        }

        return reportes;
    }

    public void MarcarSalida(Guid visitaId)
    {
        var visita = repo.ObtenerPorId(visitaId);
        if(visita is null)
        {
            throw new KeyNotFoundException("Visita no encontrada");
        }

        visita.MarcarSalida();
        repo.Actualizar(visita);

        if(visita.AtraccionId.HasValue)
        {
            var atraccion = atraccionServicio.ObtenerAtraccion(visita.AtraccionId.Value);
            atraccion!.AforoActual = Math.Max(0, atraccion.AforoActual - 1);
            atraccionServicio.ModificarAtraccion(visita.AtraccionId.Value, atraccion);
        }
    }
}
