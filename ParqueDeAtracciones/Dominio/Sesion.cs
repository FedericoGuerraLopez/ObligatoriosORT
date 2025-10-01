namespace Dominio;

public class Sesion
{
    private Guid _token;
    private Guid _usuarioId;
    private Rol _rolPrincipal = null!;

    public Sesion(Guid usuarioId, Rol rolPrincipal)
    {
        RolPrincipal = rolPrincipal;
        UsuarioId = usuarioId;
        Token = Guid.NewGuid();
    }

    public Sesion()
    {
        _token = Guid.NewGuid();
        _usuarioId = Guid.NewGuid();
        _rolPrincipal = new RolVisitante();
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

    public Rol RolPrincipal
    {
        get => _rolPrincipal;
        set
        {
            ArgumentNullException.ThrowIfNull(value, nameof(RolPrincipal));
            _rolPrincipal = value;
        }
    }
}
