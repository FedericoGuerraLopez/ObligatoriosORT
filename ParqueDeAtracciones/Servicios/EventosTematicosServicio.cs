using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class EventosTematicosServicio(IRepoEventoTematico repoEventoTematico, IAtraccionServicio atraccionServicio)
    : IEventosTematicosServicio
{
    public Guid AgregarEventoTematico(EventoTematico evento, List<Guid>? atraccionesIds)
    {
        ArgumentNullException.ThrowIfNull(evento);

        if(evento.Nombre == string.Empty)
        {
            throw new ArgumentException("El nombre no puede ser vacío");
        }

        if(repoEventoTematico.NombreEnUso(evento.Nombre))
        {
            throw new ArgumentException("El nombre ya está en uso");
        }

        if(atraccionesIds is { Count: > 0 })
        {
            ValidarYAgregarAtracciones(evento, atraccionesIds);
        }

        return repoEventoTematico.AgregarEventoTematico(evento);
    }

    public void EliminarEventoTematico(Guid idEvento)
    {
        repoEventoTematico.EliminarEventoTematico(idEvento);
    }

    public EventoTematico ObtenerEventoTematico(Guid idEvento)
    {
        return repoEventoTematico.ObtenerEventoTematico(idEvento);
    }

    public List<EventoTematico> ObtenerTodosLosEventosTematicos()
    {
        return repoEventoTematico.ObtenerTodosLosEventosTematicos();
    }

    public void DecrementarAforoEvento(Guid eventoId)
    {
        EventoTematico evento = repoEventoTematico.ObtenerEventoTematico(eventoId);

        if(evento.Aforo <= 0)
        {
            throw new InvalidOperationException(
                $"No hay cupos disponibles para el evento '{evento.Nombre}'.");
        }

        evento.ReducirAforo();
        repoEventoTematico.DecrementarAforoEvento(eventoId);
    }

    private void ValidarYAgregarAtracciones(EventoTematico evento, List<Guid> atraccionesIds)
    {
        foreach(Guid atraccionId in atraccionesIds)
        {
            Atraccion atraccionReal;
            try
            {
                atraccionReal = atraccionServicio.ObtenerAtraccion(atraccionId);
            }
            catch(KeyNotFoundException)
            {
                throw new InvalidOperationException(
                    $"La atracción con ID {atraccionId} no existe en el sistema.");
            }

            evento.AgregarAtraccion(atraccionReal);
        }
    }
}
