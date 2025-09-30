using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class UsuarioServicio(IRepoUsuario usuarioRepositorio) : IUsuarioServicio
{
    public Guid CrearUsuario(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        if(usuario.Correo != null && usuarioRepositorio.EmailEnUso(usuario.Correo))
        {
            throw new InvalidOperationException("El email ya existe");
        }
        else
        {
            return usuarioRepositorio.CrearUsuario(usuario);
        }
    }

    public void EliminarUsuario(Guid id)
    {
        if (!usuarioRepositorio.ExisteUsuario(id))
        {
            throw new InvalidOperationException($"El usuario con ID {id} no existe");
        }

        usuarioRepositorio.EliminarUsuario(id);
    }

    public void ModificarUsuario(Guid id, Usuario usuario)
    {
        if (!usuarioRepositorio.ExisteUsuario(id))
        {
            throw new InvalidOperationException($"El usuario con ID {id} no existe");
        }

        var usuarioAModificar = usuarioRepositorio.ObtenerUsuarioPorID(id);
        usuarioAModificar.Nombre = usuario.Nombre;
        usuarioAModificar.Apellido = usuario.Apellido;
        usuarioAModificar.Correo = usuario.Correo;
        usuarioAModificar.Contrasena = usuario.Contrasena;
        usuarioAModificar.Roles = usuario.Roles;
        usuarioRepositorio.ModificarUsuario(id, usuarioAModificar);
    }

    public Usuario ObtenerUsuarioPorID(Guid id)
    {
        if (!usuarioRepositorio.ExisteUsuario(id))
        {
            throw new InvalidOperationException($"El usuario con ID {id} no existe");
        }

        return usuarioRepositorio.ObtenerUsuarioPorID(id);
    }

    public List<Usuario> ObtenerUsuarios()
    {
        return usuarioRepositorio.ObtenerUsuarios();
    }
}
