namespace Dominio;

public class Sesion
{
    private Guid _token;
    private Guid _usuarioId;

    private List<Rol> _roles = [];

    public Sesion(Guid usuarioId, IEnumerable<Rol> roles)
    {
        UsuarioId = usuarioId;
        Roles = roles?.ToList() ?? throw new ArgumentNullException(nameof(roles));
        if(Roles.Count == 0)
        {
            throw new ArgumentException("La sesión debe contener al menos un rol.", nameof(roles));
        }

        Token = Guid.NewGuid();
    }

    public Sesion()
    {
        Roles = [];
    }

    public Guid Token
    {
        get => _token;
        set
        {
            if(value == Guid.Empty)
            {
                throw new ArgumentException("Token inválido", nameof(Token));
            }

            _token = value;
        }
    }

    public Guid UsuarioId
    {
        get => _usuarioId;
        set
        {
            if(value == Guid.Empty)
            {
                throw new ArgumentException("UsuarioId inválido", nameof(UsuarioId));
            }

            _usuarioId = value;
        }
    }

    public List<Rol> Roles
    {
        get => _roles;
        set
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Roles));
            _roles = value;
        }
    }
}
