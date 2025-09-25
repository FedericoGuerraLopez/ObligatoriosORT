using System.ComponentModel.DataAnnotations;

namespace Modelos.Request;

public class UsuarioRequest
{
    public UsuarioRequest(string nombre, string apellido, string email, string contrasena, List<RolRequest> roles)
    {
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        Contrasena = contrasena;
        Roles = roles;
    }

    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Email { get; set; }
    public string Contrasena { get; set; }

    public List<RolRequest> Roles { get; set; }
}
