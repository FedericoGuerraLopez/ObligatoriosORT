using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoRecompensa
{
    public bool NombreEnUso(string nombre);
    public Guid AgregarRecompensa(Recompensa rec);

    Recompensa? ObtenerRecompensa(Guid id);
}
