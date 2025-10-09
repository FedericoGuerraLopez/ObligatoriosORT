using Dominio;

namespace Servicios.Interfaces;

public interface IEventosTematicosServicio
{
    public Guid AgregarEventoTematico(EventoTematico eventosTematicosRequest, List<Guid>? atraccionesIds);
    public void EliminarEventoTematico(Guid idEvento);

    public EventoTematico ObtenerEventoTematico(Guid idEvento);

    public List<EventoTematico> ObtenerTodosLosEventosTematicos();
    public void DecrementarAforoEvento(Guid eventoId);
}
