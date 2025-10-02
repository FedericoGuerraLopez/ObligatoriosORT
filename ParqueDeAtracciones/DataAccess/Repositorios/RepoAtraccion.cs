using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoAtraccion : IRepoAtraccion
{
    private readonly ContextoSQL _contexto;

    public RepoAtraccion(ContextoSQL context)
    {
        _contexto = context;
    }

    public List<Atraccion> ObtenerAtracciones()
    {
        return _contexto.Set<Atraccion>().AsQueryable<Atraccion>().ToList();
    }

    public void EliminarAtraccion(Guid idAtraccion)
    {
        throw new NotImplementedException();
    }

    public Atraccion ObtenerAtraccion(Guid idAtraccion)
    {
        throw new NotImplementedException();
    }

    public bool NombreEnUso(string nombreEnUso)
    {
        throw new NotImplementedException();
    }

    public Guid AgregarAtraccion(Atraccion atraccion)
    {
        _contexto.Set<Atraccion>().Add(atraccion);
        _contexto.SaveChanges();

        return atraccion.Id;
    }
}
