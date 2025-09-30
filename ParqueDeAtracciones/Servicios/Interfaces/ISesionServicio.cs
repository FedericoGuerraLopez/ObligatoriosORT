using Dominio;
using Modelos.Response;

namespace Servicios.Interfaces;

public interface ISesionServicio
{
    public Sesion Autenticar(string reqCorreo, string reqContrasena);
    public void Logout(Guid guid);
}
