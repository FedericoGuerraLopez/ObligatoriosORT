namespace Dominio;

public class Sesion
{
    public Guid Token { get; set; } = Guid.NewGuid();
    public Guid UsuarioId { get; set; }
    public Rol RolPrincipal { get; set; } = null!;

    public Sesion(Guid usuarioId, Rol rolPrincipal)
    {
        RolPrincipal = rolPrincipal;
        UsuarioId = usuarioId;
        Token = Guid.NewGuid();
    }

    public Sesion()
    {
    }
}
