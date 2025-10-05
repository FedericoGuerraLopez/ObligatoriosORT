using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class VisitaServicio(
    IRepoVisita repo,
    IFechaHoraServicio fechaHora,
    IRepoUsuario repoUsuario,
    IRepoAtraccion repoAtraccion,
    IUsuarioServicio usuarioServicio)
    : IVisitaServicio
{
    public Guid CrearVisita(Guid usuarioId, Guid atraccionId)
    {
        if (!repoUsuario.ExisteUsuario(usuarioId))
        {
            throw new KeyNotFoundException("Usuario no encontrado");
        }

        if (!repoAtraccion.ExisteAtraccion(atraccionId))
        {
            throw new KeyNotFoundException("Atracción no encontrada");
        }

        var atraccion = repoAtraccion.ObtenerAtraccion(atraccionId);
        var usuario = repoUsuario.ObtenerUsuarioPorID(usuarioId);

        if (atraccion.CantidadIncidencias > 0)
        {
            throw new InvalidOperationException("La atracción tiene incidencias activas y no admite ingresos.");
        }

        if (atraccion.AforoActual >= atraccion.CapacidadMaxima)
        {
            throw new InvalidOperationException("Aforo completo: no se permite el ingreso a la atracción.");
        }

        DateTime ahora = fechaHora.ObtenerAhora();
        var rolVisitante = usuario.Roles
            .OfType<RolVisitante>()
            .FirstOrDefault();

        if(rolVisitante != null && rolVisitante.FechaNacimiento != default)
        {
            var hoy = fechaHora.ObtenerAhora().Date;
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

        usuarioServicio.TieneTicketValidoParaAtraccion(usuarioId, atraccionId);

        var visita = new Visita
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            AtraccionId = atraccionId,
            FechaVisita = ahora
        };

        return repo.Crear(visita);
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
        throw new NotImplementedException();
    }
}
