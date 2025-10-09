namespace Modelos.Request;

public class UsuarioLoginRequest
{
    public string Correo { get; set; } = null!;
    public string Contrasena { get; set; } = null!;
}
