using Dominio;
using Modelos.Request;

namespace Servicios;

public interface IEventosTematicosServicio
{
    public Guid AgregarEventoTematico(EventosTematicosRequest eventosTematicosRequest);
    public void EliminarEventoTematico(Guid idEvento);

    public EventosTematicos ObtenerEventoTematico(Guid idEvento);

    public List<EventosTematicos> ObtenerTodosLosEventosTematicos();
}
