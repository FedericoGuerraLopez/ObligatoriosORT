using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public abstract class RepoAtraccion : IRepoAtraccion
{
    public abstract Guid AgregarAtraccion(Atraccion atraccion);
    public abstract List<Atraccion> ObtenerAtracciones();
    public void EliminarAtraccion(Guid idAtraccion)
    {
    }

    public Atraccion? ObtenerAtraccion(Guid idAtraccion)
    {
        return new Atraccion();
    }

    public bool NombreEnUso(string nombreEnUso)
    {
        return true;
    }
}
