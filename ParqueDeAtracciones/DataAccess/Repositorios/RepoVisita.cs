using DataAccess.Repositorios.Interfaces;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositorios;

public class RepoVisita(ContextoSQL ctx) : IRepoVisita
{
    public Guid Crear(Visita visita)
    {
        if(ctx.Visitas.AsNoTracking().Any(v => v.Id == visita.Id))
        {
            throw new ArgumentException("Ya existe una visita con ese Id.");
        }

        ctx.Visitas.Add(visita);
        ctx.SaveChanges();
        return visita.Id;
    }

    public Visita ObtenerPorId(Guid id)
    {
        return ctx.Visitas.AsNoTracking().FirstOrDefault(v => v.Id == id);
    }

    public List<Visita> ObtenerPorUsuario(Guid usuarioId)
    {
        return ctx.Visitas.AsNoTracking()
            .Where(v => v.UsuarioId == usuarioId)
            .OrderBy(v => v.FechaVisita)
            .ToList();
    }

    public List<Visita> ObtenerEntre(DateTime desde, DateTime hasta)
    {
        return ctx.Visitas
            .AsNoTracking()
            .Where(v => v.FechaVisita >= desde && v.FechaVisita <= hasta)
            .ToList();
    }

    public void Actualizar(Visita visita)
    {
        ArgumentNullException.ThrowIfNull(visita);
        var local = ctx.Visitas.Local.FirstOrDefault(v => v.Id == visita.Id);
        if (local != null)
        {
            ctx.Entry(local).State = EntityState.Detached;
        }

        ctx.Visitas.Update(visita);
        ctx.SaveChanges();
    }

    public bool ExisteVisitaActiva(Guid usuarioId, Guid atraccionId)
    {
        return ctx.Set<Visita>()
            .Any(v => v.UsuarioId == usuarioId
                      && v.AtraccionId == atraccionId
                      && !v.Salio);
    }
}
