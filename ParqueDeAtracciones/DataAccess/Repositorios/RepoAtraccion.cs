using System.Data.Entity;
using DataAccess.Repositorios.Interfaces;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositorios;

public class RepoAtraccion(ContextoSQL context) : IRepoAtraccion
{
    public List<Atraccion> ObtenerAtracciones()
    {
        return context.Set<Atraccion>().AsQueryable<Atraccion>().ToList();
    }

    public void EliminarAtraccion(Guid idAtraccion)
    {
        try
        {
            Atraccion atraccion = ObtenerAtraccion(idAtraccion);
            context.Set<Atraccion>().Remove(atraccion);
            context.SaveChanges();
        }
        catch(DbUpdateException e)
        {
            throw new DbUpdateException(e.Message);
        }
    }

    public Atraccion ObtenerAtraccion(Guid idAtraccion)
    {
        Atraccion? atr = context.Set<Atraccion>().Find(idAtraccion);

        if(atr is null)
        {
            throw new KeyNotFoundException($"No se encontró la atracción {idAtraccion}.");
        }

        return atr;
    }

    public bool NombreEnUso(string nombreEnUso)
    {
        return context.Set<Atraccion>().Any(a => a.Nombre == nombreEnUso);
    }

    public Guid AgregarAtraccion(Atraccion atraccion)
    {
        Guid id = atraccion.Id;
        var yaExisteId = QueryableExtensions.AsNoTracking(context.Set<Atraccion>()).Any(a => a.Id == id);

        if(yaExisteId)
        {
            throw new ArgumentException();
        }

        try
        {
            context.Set<Atraccion>().Add(atraccion);
            context.SaveChanges();
        }
        catch(Exception ex)
        {
            throw new DbUpdateException(ex.Message);
        }

        return atraccion.Id;
    }

    public bool ExisteAtraccion(Guid idAtraccion)
    {
        return QueryableExtensions.AsNoTracking(context.Set<Atraccion>()).Any(a => a.Id == idAtraccion);
    }

    public void ModificarAtraccion(Guid id, Atraccion atraccion)
    {
        Atraccion? existe = context.Set<Atraccion>().FirstOrDefault(a => a.Id == id);
        if(existe is null)
        {
            throw new KeyNotFoundException($"No se encontró la atracción {id}.");
        }

        existe.Nombre = atraccion.Nombre;
        existe.Tipo = atraccion.Tipo;
        existe.Descripcion = atraccion.Descripcion;
        existe.EdadMinima = atraccion.EdadMinima;
        existe.CapacidadMaxima = atraccion.CapacidadMaxima;
        existe.AforoActual = atraccion.AforoActual;
        existe.CantidadIncidencias = atraccion.CantidadIncidencias;
        context.SaveChanges();
    }
}
