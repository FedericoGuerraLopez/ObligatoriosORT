using System.Security.Authentication;
using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class SesionServicio(IRepoUsuario repoUsuario, IRepoSesion repoSesion) : ISesionServicio
{
    public Sesion Autenticar(string correo, string contrasena)
    {
        Usuario? usuario = repoUsuario.ObtenerUsuarios()
            .FirstOrDefault(u => u.Correo == correo && u.Contrasena == contrasena);

        if(usuario is null)
        {
            throw new InvalidCredentialException("Credenciales inválidas");
        }

        Rol? rolActivo = usuario.Roles.FirstOrDefault();

        var sesion = new Sesion { Token = Guid.NewGuid(), UsuarioId = usuario.Nfc, RolPrincipal = rolActivo };

        repoSesion.Crear(sesion);
        return sesion;
    }

    public void Logout(Guid guid)
    {
        Sesion sesion = repoSesion.ObtenerPorToken(guid) ?? throw new KeyNotFoundException("Sesión no encontrada");
        repoSesion.Eliminar(sesion);
    }

    public bool EsValida(Guid token)
    {
        return repoSesion.ObtenerPorToken(token) is not null;
    }

    public string ObtenerRolPorSession(Guid token)
    {
        Sesion sesion = repoSesion.ObtenerPorToken(token);
        return sesion.RolPrincipal.Nombre;
    }

    public Usuario ObtenerUsuarioIdPorToken(Guid tokenParseado)
    {
        Sesion sesion = repoSesion.ObtenerPorToken(tokenParseado) ??
                        throw new UnauthorizedAccessException("Sesión no encontrada para el token");

        Usuario usuario = repoUsuario.ObtenerUsuarioPorID(sesion.UsuarioId);
        if(usuario == null)
        {
            throw new KeyNotFoundException("Usuario no encontrado para la sesión");
        }

        return usuario;
    }
}
