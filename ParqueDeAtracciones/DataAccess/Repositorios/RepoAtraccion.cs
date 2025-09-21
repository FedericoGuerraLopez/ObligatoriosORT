using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public abstract class RepoAtraccion
{
    public abstract Guid AgregarAtraccion(Atraccion atraccion);
    public abstract List<Atraccion> ObtenerAtracciones();
    public void EliminarAtraccion(Guid idAtraccion){}
}
