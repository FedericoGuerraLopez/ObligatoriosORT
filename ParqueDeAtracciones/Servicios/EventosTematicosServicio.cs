using DataAccess.Repositorios.Interfaces;
using Dominio;
using Modelos.Request;

namespace Servicios;

public class EventosTematicosServicio : IEventosTematicosServicio
{
    private readonly IRepoEventoTematico _repoEventoTematico;

    public EventosTematicosServicio(IRepoEventoTematico repoEventoTematico)
    {
        _repoEventoTematico = repoEventoTematico;
    }

    public Guid AgregarEventoTematico(EventoTematico eventosTematicosRequest)
    {
        return _repoEventoTematico.AgregarEventoTematico(eventosTematicosRequest);
    }

    public void EliminarEventoTematico(Guid idEvento)
    {
        _repoEventoTematico.EliminarEventoTematico(idEvento);
    }

    public EventoTematico ObtenerEventoTematico(Guid idEvento)
    {
        throw new NotImplementedException();
    }

    public List<EventoTematico> ObtenerTodosLosEventosTematicos()
    {
        throw new NotImplementedException();
    }
}
