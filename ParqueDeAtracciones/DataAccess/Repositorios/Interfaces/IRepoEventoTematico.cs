using Dominio;
using Modelos.Request;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoEventoTematico
{
    public Guid AgregarEventoTematico(EventoTematico eventoTematico);

    public bool NombreEnUso(string nombre);
}
