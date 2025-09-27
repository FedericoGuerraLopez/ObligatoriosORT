using Dominio;
using Modelos.Response;

namespace Servicios.Interfaces;

public interface IUsuarioServicio
{
    public Guid CrearUsuario(Usuario usuario);
    public void EliminarUsuario(Guid id);
    public void ModificarUsuario(Guid id, Usuario usuario);
    public UsuarioResponse ObtenerUsuarioPorID(Guid id);
}
