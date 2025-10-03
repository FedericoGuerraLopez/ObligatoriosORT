using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoSesion : IRepoSesion
{
    public void Crear(Sesion s)
    {
        throw new NotImplementedException();
    }

    public Sesion ObtenerPorToken(Guid token)
    {
        throw new NotImplementedException();
    }

    public void Eliminar(Sesion ses)
    {
        throw new NotImplementedException();
    }
}
