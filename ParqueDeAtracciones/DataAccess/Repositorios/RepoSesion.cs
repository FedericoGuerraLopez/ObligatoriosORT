using DataAccess.Repositorios.Interfaces;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositorios;

public class RepoSesion(ContextoSQL context) : IRepoSesion
{
    public void Crear(Sesion s)
    {
        var tokenEnUso = context.Set<Sesion>().AsNoTracking().Any(x => x.Token == s.Token);
        if(tokenEnUso)
        {
            throw new ArgumentException("Ya existe una sesión con ese token.");
        }

        context.Set<Sesion>().Add(s);
        context.SaveChanges();
    }

    public Sesion ObtenerPorToken(Guid token)
    {
        return context.Set<Sesion>()
            .Include(s => s.Roles)
            .FirstOrDefault(x => x.Token == token)!;
    }

    public void Eliminar(Sesion ses)
    {
        Sesion? existente = context.Set<Sesion>().FirstOrDefault(x => x.Token == ses.Token);
        if(existente is null)
        {
            throw new KeyNotFoundException("Sesión no encontrada");
        }

        context.Set<Sesion>().Remove(existente);
        context.SaveChanges();
    }
}
