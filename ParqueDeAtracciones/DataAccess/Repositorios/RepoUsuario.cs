using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoUsuario : IRepoUsuario
{
    public Guid CrearUsuario(Usuario usuario)
    {
        throw new NotImplementedException();
    }

    public bool EmailEnUso(string email)
    {
        throw new NotImplementedException();
    }

    public void EliminarUsuario(Guid id)
    {
        throw new NotImplementedException();
    }

    public bool ExisteUsuario(Guid id)
    {
        throw new NotImplementedException();
    }

    public Usuario ObtenerUsuarioPorID(Guid id)
    {
        throw new NotImplementedException();
    }

    public List<Usuario> ObtenerUsuarios()
    {
        throw new NotImplementedException();
    }

    public void ModificarUsuario(Guid id, Usuario usuario)
    {
        throw new NotImplementedException();
    }
}
