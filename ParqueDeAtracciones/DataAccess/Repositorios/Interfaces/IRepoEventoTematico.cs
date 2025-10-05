using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoEventoTematico
{
    public Guid AgregarEventoTematico(EventoTematico eventoTematico);

    public void EliminarEventoTematico(Guid idEvento);

    public EventoTematico ObtenerEventoTematico(Guid idEvento);

    public List<EventoTematico> ObtenerTodosLosEventosTematicos();

    public bool NombreEnUso(string? nombre);
    public void DecrementarAforoEvento(Guid eventoId);
}
