namespace Dominio;

public class Sesion
{
    private Guid _token;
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

    public Guid Token
    {
        get => _token;
        set
        {
            if (value == Guid.Empty)
            {
                throw new ArgumentException("El token de sesión no puede ser vacío.");
            }

            _token = value;
        }
    }
}
