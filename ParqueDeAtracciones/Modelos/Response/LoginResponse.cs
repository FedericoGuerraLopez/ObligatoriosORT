namespace Modelos.Response;

public class LoginResponse
{
    public Guid UsuarioId { get; set; }
    public Guid SessionString { get; set; }
    public string RolPrincipal { get; set; } = string.Empty;
}
