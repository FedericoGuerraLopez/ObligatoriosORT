using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoVisita
{
    public Guid Crear(Visita visita);
}
