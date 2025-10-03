using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoSesion(ContextoSQL context) : IRepoSesion
{
    public void Crear(Sesion s)
    {
        context.Set<Sesion>().Add(s);
        context.SaveChanges();
    }

    public Sesion ObtenerPorToken(Guid token)
    {
        return context.Set<Sesion>().FirstOrDefault(x => x.Token == token)!;
    }

    public void Eliminar(Sesion ses)
    {
        throw new NotImplementedException();
    }
}
