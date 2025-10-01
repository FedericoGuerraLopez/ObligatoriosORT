using System.Security.Authentication;
using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class SesionServicio : ISesionServicio
{
    private readonly IRepoSesion _repoSesion;
    private readonly IRepoUsuario _repoUsuario;

    public SesionServicio(IRepoUsuario repoUsuario, IRepoSesion repoSesion)
    {
        _repoUsuario = repoUsuario;
        _repoSesion = repoSesion;
    }

    public Sesion Autenticar(string correo, string contrasena)
    {
        Usuario? usuario = _repoUsuario.ObtenerUsuarios()
            .FirstOrDefault(u => u.Correo == correo && u.Contrasena == contrasena);

        if(usuario is null)
        {
            throw new InvalidCredentialException("Credenciales inválidas");
        }

        Rol? rolActivo = usuario.Roles.FirstOrDefault();

        var sesion = new Sesion { Token = Guid.NewGuid(), UsuarioId = usuario.Nfc, RolPrincipal = rolActivo };

        _repoSesion.Crear(sesion);
        return sesion;
    }

    public void Logout(Guid guid)
    {
        Sesion sesion = _repoSesion.ObtenerPorToken(guid) ?? throw new KeyNotFoundException("Sesión no encontrada");
        _repoSesion.Eliminar(sesion);
    }
}
