namespace Modelos.Response;

public class LoginResponse
{
    public Guid UsuarioId { get; set; }
    public Guid SessionString { get; set; }
    public List<string> Roles { get; set; } = new();
}
