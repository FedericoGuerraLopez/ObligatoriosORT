using Modelos.Request;

namespace Servicios.Interfaces;

public interface IUsuarioServicio
{
    public Guid CrearUsuario(UsuarioRequest usuario);
    public void EliminarUsuario(Guid id);
}
