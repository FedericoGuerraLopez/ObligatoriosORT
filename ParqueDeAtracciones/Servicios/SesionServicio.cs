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

        if (usuario is null)
        {
            throw new InvalidCredentialException("Credenciales inválidas");
        }

        var roles = usuario.Roles.ToList();
        if (roles.Count == 0)
        {
            throw new InvalidOperationException("El usuario no tiene roles asignados.");
        }

        var sesion = new Sesion
        {
            Token = Guid.NewGuid(),
            UsuarioId = usuario.Nfc,
            Roles = roles
        };

        repoSesion.Crear(sesion);
        return sesion;
    }

    public List<string> ObtenerRolesPorSession(Guid token)
    {
        Sesion sesion = repoSesion.ObtenerPorToken(token)
                        ?? throw new UnauthorizedAccessException("Sesión no encontrada para el token");
        return sesion.Roles.Select(r => r.Nombre).ToList();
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
