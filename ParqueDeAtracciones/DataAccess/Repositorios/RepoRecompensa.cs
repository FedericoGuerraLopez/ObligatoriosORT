using DataAccess.Repositorios.Interfaces;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositorios;

public class RepoRecompensa(ContextoSQL context) : IRepoRecompensa
{
    public bool NombreEnUso(string nombre)
    {
        return context.Set<Recompensa>().AsNoTracking().Any(r => r.Nombre == nombre);
    }

    public Guid AgregarRecompensa(Recompensa rec)
    {
        ArgumentNullException.ThrowIfNull(rec);
        var id = rec.Id;
        var yaExisteId = context.Set<Recompensa>().AsNoTracking().Any(r => r.Id == id);
        if(yaExisteId)
        {
            throw new ArgumentException("Ya existe una recompensa con ese Id.");
        }

        if(NombreEnUso(rec.Nombre!))
        {
            throw new ArgumentException("El nombre de la recompensa ya está en uso.");
        }

        try
        {
            context.Set<Recompensa>().Add(rec);
            context.SaveChanges();
        }
        catch(DbUpdateException ex)
        {
            throw new DbUpdateException(ex.Message, ex);
        }

        return rec.Id;
    }

    public Recompensa? ObtenerRecompensa(Guid id)
    {
        var rec = context.Set<Recompensa>().Find(id);
        if(rec is null)
        {
            throw new KeyNotFoundException($"No se encontró la recompensa {id}.");
        }

        return rec;
    }

    public void ModificarRecompensa(Guid recompensaId, Recompensa recompensa)
    {
        var existe = context.Set<Recompensa>().FirstOrDefault(r => r.Id == recompensaId);
        if(existe is null)
        {
            throw new KeyNotFoundException($"No se encontró la recompensa {recompensaId}.");
        }

        if(!string.Equals(existe.Nombre, recompensa.Nombre, StringComparison.Ordinal) &&
           NombreEnUso(recompensa.Nombre!))
        {
            throw new ArgumentException("El nombre de la recompensa ya está en uso.");
        }

        existe.Nombre = recompensa.Nombre;
        existe.Descripcion = recompensa.Descripcion;
        existe.CostoPuntos = recompensa.CostoPuntos;
        existe.CantidadDisponible = recompensa.CantidadDisponible;
        existe.NivelMembresiaRequerido = recompensa.NivelMembresiaRequerido;

        context.SaveChanges();
    }

    public void GuardarCambios()
    {
        context.SaveChanges();
    }

    public List<Recompensa> ObtenerRecompensas()
    {
        return context.Set<Recompensa>()
            .AsNoTracking()
            .OrderBy(r => r.Nombre)
            .ToList();
    }
}
