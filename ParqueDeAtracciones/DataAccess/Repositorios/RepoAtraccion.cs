using System.Data.Entity;
using DataAccess.Repositorios.Interfaces;
using Dominio;
using Microsoft.EntityFrameworkCore;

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
        try
        {
            Atraccion atraccion = ObtenerAtraccion(idAtraccion);
            _contexto.Set<Atraccion>().Remove(atraccion);
            _contexto.SaveChanges();
        }
        catch(DbUpdateException e)
        {
            throw new DbUpdateException(e.Message);
        }
    }

    public Atraccion ObtenerAtraccion(Guid idAtraccion)
    {
        Atraccion? atr = _contexto.Set<Atraccion>().Find(idAtraccion);

        if(atr is null)
        {
            throw new KeyNotFoundException($"No se encontró la atracción {idAtraccion}.");
        }

        return atr;
    }

    public bool NombreEnUso(string nombreEnUso)
    {
        return _contexto.Set<Atraccion>().Any(a => a.Nombre == nombreEnUso);
    }

    public Guid AgregarAtraccion(Atraccion atraccion)
    {
        Guid id = atraccion.Id;
        var yaExisteId = QueryableExtensions.AsNoTracking(_contexto.Set<Atraccion>()).Any(a => a.Id == id);

        if(yaExisteId)
        {
            throw new ArgumentException();
        }

        try
        {
            _contexto.Set<Atraccion>().Add(atraccion);
            _contexto.SaveChanges();
        }
        catch(Exception ex)
        {
            throw new DbUpdateException(ex.Message);
        }

        return atraccion.Id;
    }
}
