using System.ComponentModel.DataAnnotations;

namespace Modelos.Request;

public class UsuarioRequest
{
    public UsuarioRequest(string nombre, string apellido, string email, string contrasena)
    {
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        Contrasena = contrasena;
    }

    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Email { get; set; }
    public string Contrasena { get; set; }
}
