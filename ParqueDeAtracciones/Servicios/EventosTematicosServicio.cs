using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class EventosTematicosServicio(IRepoEventoTematico repoEventoTematico) : IEventosTematicosServicio
{
    public Guid AgregarEventoTematico(EventoTematico eventosTematicosRequest)
    {
        ArgumentNullException.ThrowIfNull(eventosTematicosRequest);

        if(eventosTematicosRequest.Nombre == string.Empty)
        {
            throw new ArgumentNullException();
        }

        if(repoEventoTematico.NombreEnUso(eventosTematicosRequest.Nombre))
        {
            throw new ArgumentException();
        }

        return repoEventoTematico.AgregarEventoTematico(eventosTematicosRequest);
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
}
