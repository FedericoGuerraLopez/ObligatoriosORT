using Dominio;
using Modelos.Request;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoEventoTematico
{
    public Guid AgregarEventoTematico(EventoTematico eventoTematico);

    public void EliminarEventoTematico(Guid idEvento);

    public EventoTematico ObtenerEventoTematico(Guid idEvento);

    public bool NombreEnUso(string nombre);
}
