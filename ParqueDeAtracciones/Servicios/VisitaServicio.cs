using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class VisitaServicio(
    IRepoVisita repo,
    IFechaHoraServicio fechaHora,
    IRepoUsuario repoUsuario,
    IRepoAtraccion repoAtraccion,
    IUsuarioServicio usuarioServicio,
    IPuntuacionServicio puntuacionServicio)
    : IVisitaServicio
{
    public Guid CrearVisita(Guid usuarioId, Guid atraccionId)
    {
        if(!repoUsuario.ExisteUsuario(usuarioId))
        {
            throw new KeyNotFoundException("Usuario no encontrado");
        }

        if(!repoAtraccion.ExisteAtraccion(atraccionId))
        {
            throw new KeyNotFoundException("Atracción no encontrada");
        }

        Atraccion? atraccion = repoAtraccion.ObtenerAtraccion(atraccionId);
        Usuario usuario = repoUsuario.ObtenerUsuarioPorID(usuarioId);

        if(atraccion!.CantidadIncidencias > 0)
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

        var puntosGanados = puntuacionServicio.OtorgarPuntos(atraccion!, usuario);

        var visita = new Visita
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            AtraccionId = atraccionId,
            FechaVisita = ahora
        };
        visita.Puntuacion = puntosGanados;

        usuario.Visitas ??= [];
        usuario.Visitas.Add(visita);
        atraccion.AforoActual = atraccion.AforoActual + 1;
        var visitaId = repo.Crear(visita);
        try
        {
            puntuacionServicio.RegistrarEvento(
                usuarioId,
                origen: "Visita",
                detalle: atraccion.Nombre,
                puntos: puntosGanados,
                estrategiaNombre: puntuacionServicio.ObtenerEstrategiaActiva().Nombre
            );
        }
        catch
        {
            // ignored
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
        if(!repoUsuario.ExisteUsuario(usuarioId))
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
            Atraccion? atr = repoAtraccion.ObtenerAtraccion(c.AtraccionId);
            var nombre = atr?.Nombre ?? "(Atracción no disponible)";

            reportes.Add(new Reporte
            {
                AtraccionId = c.AtraccionId,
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
        var atr = repoAtraccion.ObtenerAtraccion(visita.AtraccionId);
        atr.AforoActual = Math.Max(0, atr.AforoActual - 1);
    }
}
