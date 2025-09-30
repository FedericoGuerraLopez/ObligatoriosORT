using Modelos.Response;
using Servicios.Interfaces;

namespace Servicios;

public class SesionServicio : ISesionServicio
{
    public LoginResponse Autenticar(string reqCorreo, string reqContrasena)
    {
        throw new NotImplementedException();
    }

    public void Logout(Guid guid)
    {
        throw new NotImplementedException();
    }
}
