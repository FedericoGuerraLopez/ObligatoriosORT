using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoUsuario
{
    public Guid CrearUsuario(Usuario usuario);
    public bool EmailEnUso(string email);
    public void EliminarUsuario(Guid id);
    public bool ExisteUsuario(Guid id);
    public Usuario ObtenerUsuarioPorID(Guid id);
    public List<Usuario> ObtenerUsuarios();
    public void ModificarUsuario(Guid id, Usuario usuario);
}
