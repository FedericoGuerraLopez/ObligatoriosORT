using Modelos.Response;

namespace Servicios.Interfaces;

public interface ISesionServicio
{
    public LoginResponse Autenticar(string reqCorreo, string reqContrasena);
    public void Logout(Guid guid);
}
