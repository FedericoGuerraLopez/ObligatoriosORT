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
        if(eventosTematicosRequest.Nombre == string.Empty)
        {
            throw new ArgumentNullException();
        }

        ArgumentNullException.ThrowIfNull(eventosTematicosRequest);
        if(_repoEventoTematico.NombreEnUso(eventosTematicosRequest.Nombre))
        {
            throw new ArgumentException();
        }

        return _repoEventoTematico.AgregarEventoTematico(eventosTematicosRequest);
    }

    public void EliminarEventoTematico(Guid idEvento)
    {
        _repoEventoTematico.EliminarEventoTematico(idEvento);
    }

    public EventoTematico ObtenerEventoTematico(Guid idEvento)
    {
       return _repoEventoTematico.ObtenerEventoTematico(idEvento);
    }

    public List<EventoTematico> ObtenerTodosLosEventosTematicos()
    {
       return _repoEventoTematico.ObtenerTodosLosEventosTematicos();
    }
}
