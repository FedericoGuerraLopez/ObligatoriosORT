using Dominio;

namespace Servicios.Interfaces;

public interface ISesionServicio
{
    public Sesion Autenticar(string reqCorreo, string reqContrasena);
    public void Logout(Guid guid);

    public bool EsValida(Guid token);

    public string ObtenerRolPorSession(Guid token);
    public Usuario ObtenerUsuarioIdPorToken(Guid tokenParseado);
}
