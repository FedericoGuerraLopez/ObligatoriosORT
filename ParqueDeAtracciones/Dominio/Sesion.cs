namespace Dominio;

public class Sesion
{
    public Guid Token { get; set; } = Guid.NewGuid();
    public Guid UsuarioId { get; set; }
    public Rol RolPrincipal { get; set; } = null!;
}
