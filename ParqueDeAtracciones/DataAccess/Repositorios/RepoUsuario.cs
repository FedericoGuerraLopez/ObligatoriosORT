using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoUsuario(ContextoSQL context) : IRepoUsuario
{
    public Guid CrearUsuario(Usuario usuario)
    {
        context.Set<Usuario>().Add(usuario);
        context.SaveChanges();
        return usuario.Nfc;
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
        return context.Set<Usuario>().AsQueryable().ToList();
    }

    public void ModificarUsuario(Guid id, Usuario usuario)
    {
        throw new NotImplementedException();
    }
}
