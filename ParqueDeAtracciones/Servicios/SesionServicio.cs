using System.Security.Authentication;
using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class SesionServicio : ISesionServicio
{
    private readonly IRepoUsuario _repoUsuario;
    private readonly IRepoSesion _repoSesion;

    public SesionServicio(IRepoUsuario repoUsuario, IRepoSesion repoSesion)
    {
        _repoUsuario = repoUsuario;
        _repoSesion = repoSesion;
    }

    public Sesion Autenticar(string correo, string contrasena)
    {
        var usuario = _repoUsuario.ObtenerUsuarios()
            .FirstOrDefault(u => u.Correo == correo && u.Contrasena == contrasena);

        if (usuario is null)
        {
            throw new InvalidCredentialException("Credenciales inválidas");
        }

        var rolActivo = usuario.Roles.FirstOrDefault();

        var sesion = new Sesion
        {
            Token = Guid.NewGuid(),
            UsuarioId = usuario.Nfc,
            RolPrincipal = rolActivo
        };

        _repoSesion.Crear(sesion);
        return sesion;
    }

    public void Logout(Guid guid)
    {
        var sesion = _repoSesion.ObtenerPorToken(guid) ?? throw new KeyNotFoundException("Sesión no encontrada");
        _repoSesion.Eliminar(sesion);
    }
}
