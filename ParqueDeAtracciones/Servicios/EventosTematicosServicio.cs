using DataAccess.Repositorios.Interfaces;
using Dominio;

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
        ArgumentNullException.ThrowIfNull(eventosTematicosRequest);

        if(eventosTematicosRequest.Nombre == string.Empty)
        {
            throw new ArgumentNullException();
        }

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
