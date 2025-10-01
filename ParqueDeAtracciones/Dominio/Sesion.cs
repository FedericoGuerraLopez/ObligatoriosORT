namespace Dominio;

public class Sesion
{
    public Guid Token { get; set; } = Guid.NewGuid();
    private Guid _usuarioId;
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

    public Guid UsuarioId
    {
        get => _usuarioId;
        set
        {
            if(value == Guid.Empty)
            {
                throw new ArgumentException("El UsuarioId no puede ser vacío.");
            }

            _usuarioId = value;
        }
    }
}
