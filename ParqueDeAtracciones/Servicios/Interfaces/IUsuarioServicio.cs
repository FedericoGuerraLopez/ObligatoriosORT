using Dominio;
using Modelos.Request;

namespace Servicios.Interfaces;

public interface IUsuarioServicio
{
    public Guid CrearUsuario(UsuarioRequest usuario);
    public void EliminarUsuario(Guid id);
    public void ModificarUsuario(Guid id, Usuario usuario);
}
