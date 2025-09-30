namespace Dominio;

public class Usuario
{
    private Guid _nfc;
    private string? _nombre;
    private string? _apellido;
    private string? _correo;
    private string? _contrasena;
    private List<Rol> _roles;

    public Guid Nfc
    {
        get => _nfc;
        set => _nfc = value;
    }

    public string? Nombre
    {
        get => _nombre;
        set
        {
            if(value == null)
            {
                var mensaje = "El nombre no puede ser nulo";
                throw new ArgumentNullException(mensaje);
            }
            else if(string.IsNullOrEmpty(value))
            {
                var mensaje = "El nombre no puede ser vacío";
                throw new ArgumentException(mensaje);
            }
            else if(value.Length < 3 || value.Length > 10)
            {
                var mensaje = "El nombre debe tener entre 3 y 10 caracteres";
                throw new ArgumentException(mensaje);
            }
            else if(value.Contains(" "))
            {
                var mensaje = "El nombre no puede tener espacios";
                throw new ArgumentException(mensaje);
            }

            _nombre = value;
        }
    }

    public string? Apellido
    {
        get => _apellido;
        set
        {
            if(value == null)
            {
                var mensaje = "El apellido no puede ser nulo";
                throw new ArgumentNullException(mensaje);
            }
            else if(string.IsNullOrEmpty(value))
            {
                var mensaje = "El apellido no puede ser vacío";
                throw new ArgumentException(mensaje);
            }
            else if(value.Length < 3 || value.Length > 15)
            {
                var mensaje = "El apellido debe tener entre 3 y 15 caracteres";
                throw new ArgumentException(mensaje);
            }
            else if(value.Contains(" "))
            {
                var mensaje = "El apellido no puede tener espacios";
                throw new ArgumentException(mensaje);
            }

            _apellido = value;
        }
    }

    public string? Correo
    {
        get => _correo;
        set
        {
            if(value == null)
            {
                var mensaje = "El correo no puede ser nulo";
                throw new ArgumentNullException(mensaje);
            }
            else if(value.Equals(string.Empty))
            {
                var mensaje = "El correo no puede ser vacío";
                throw new ArgumentException(mensaje);
            }
            else if(!(value.Contains("@") && value.Contains(".")))
            {
                var mensaje = "El correo debe contener @ y .";
                throw new ArgumentException(mensaje);
            }
            else if(value.Length < 6 || value.Length > 35)
            {
                var mensaje = "El correo debe tener entre 6 y 35 caracteres";
                throw new ArgumentException(mensaje);
            }
            else if(value.Contains(" "))
            {
                var mensaje = "El correo no puede tener espacios";
                throw new ArgumentException(mensaje);
            }

            _correo = value;
        }
    }

    public string? Contrasena
    {
        get => _contrasena;
        set
        {
            if(value == null)
            {
                var mensaje = "La contrasena no puede ser nulo";
                throw new ArgumentNullException(mensaje);
            }
            else if(value.Length < 8 || value.Length > 18)
            {
                var mensaje = "La contrasena debe tener entre 8 y 18 caracteres";
                throw new ArgumentException(mensaje);
            }
            else if(!value.Any(char.IsUpper) || (!value.Any(char.IsLower)))
            {
                var mensaje = "La contrasena debe contener al menos un digito en mayuscula y uno en minuscula";
                throw new ArgumentException(mensaje);
            }
            else if(!value.Any(char.IsNumber))
            {
                var mensaje = "La contrasena debe contener al menos un numero";
                throw new ArgumentException(mensaje);
            }
            else if(value.All(char.IsLetterOrDigit))
            {
                var mensaje = "La contrasena debe contener al menos un caracter especial";
                throw new ArgumentException(mensaje);
            }

            _contrasena = value;
        }
    }

    public List<Rol> Roles
    {
        get => _roles;
        set => _roles = value;
    }

    public Usuario(string nombre, string apellido, string? correo, string? contrasena)
    {
        _nfc = Guid.NewGuid();
        _nombre = nombre;
        _apellido = apellido;
        _correo = correo;
        _contrasena = contrasena;
        _roles = [];
    }

    public Usuario()
    {
        _nfc = Guid.NewGuid();
        _nombre = "bot361";
        _apellido = "Botazo";
        _correo = "Botazo2005@gmail.com";
        _contrasena = "Botazo!66";
        _roles = [];
    }

    public void AgregarRol(Rol? rol)
    {
        if(rol == null)
        {
            var mensaje = "El rol no puede ser nulo";
            throw new ArgumentNullException(mensaje);
        }
        else if(_roles.Any(r => string.Equals(r.Nombre, rol.Nombre, StringComparison.OrdinalIgnoreCase)))
        {
            var mensaje = "El usuario ya tiene ese rol";
            throw new ArgumentException(mensaje);
        }

        _roles.Add(rol);
    }
}
