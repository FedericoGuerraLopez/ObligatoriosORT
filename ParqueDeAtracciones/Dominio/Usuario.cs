namespace Dominio;

public class Usuario
{
    private string? _apellido;
    private string? _contrasena;
    private string? _correo;
    private string? _nombre;
    public List<Visita> Visitas { get; set; }

    public Usuario(string nombre, string apellido, string? correo, string? contrasena)
    {
        Nfc = Guid.NewGuid();
        Nombre = nombre;
        Apellido = apellido;
        Correo = correo;
        Contrasena = contrasena;
        Roles = [];
        Tickets = [];
        Visitas = [];
    }

    public Usuario()
    {
        Nfc = Guid.NewGuid();
        Nombre = "bot361";
        Apellido = "Botazo";
        Correo = "Botazo2005@gmail.com";
        Contrasena = "Botazo!66";
        Roles = [];
        Tickets = [];
        Visitas = [];
    }

    public Guid Nfc { get; set; }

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

            if(string.IsNullOrEmpty(value))
            {
                var mensaje = "El nombre no puede ser vacío";
                throw new ArgumentException(mensaje);
            }

            if(value.Length < 3 || value.Length > 10)
            {
                var mensaje = "El nombre debe tener entre 3 y 10 caracteres";
                throw new ArgumentException(mensaje);
            }

            if(value.Contains(" "))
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

            if(string.IsNullOrEmpty(value))
            {
                var mensaje = "El apellido no puede ser vacío";
                throw new ArgumentException(mensaje);
            }

            if(value.Length < 3 || value.Length > 15)
            {
                var mensaje = "El apellido debe tener entre 3 y 15 caracteres";
                throw new ArgumentException(mensaje);
            }

            if(value.Contains(" "))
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

            if(value.Equals(string.Empty))
            {
                var mensaje = "El correo no puede ser vacío";
                throw new ArgumentException(mensaje);
            }

            if(!(value.Contains("@") && value.Contains(".")))
            {
                var mensaje = "El correo debe contener @ y .";
                throw new ArgumentException(mensaje);
            }

            if(value.Length < 6 || value.Length > 35)
            {
                var mensaje = "El correo debe tener entre 6 y 35 caracteres";
                throw new ArgumentException(mensaje);
            }

            if(value.Contains(" "))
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

            if(value.Length < 8 || value.Length > 18)
            {
                var mensaje = "La contrasena debe tener entre 8 y 18 caracteres";
                throw new ArgumentException(mensaje);
            }

            if(!value.Any(char.IsUpper) || !value.Any(char.IsLower))
            {
                var mensaje = "La contrasena debe contener al menos un digito en mayuscula y uno en minuscula";
                throw new ArgumentException(mensaje);
            }

            if(!value.Any(char.IsNumber))
            {
                var mensaje = "La contrasena debe contener al menos un numero";
                throw new ArgumentException(mensaje);
            }

            if(value.All(char.IsLetterOrDigit))
            {
                var mensaje = "La contrasena debe contener al menos un caracter especial";
                throw new ArgumentException(mensaje);
            }

            _contrasena = value;
        }
    }

    public List<Rol> Roles { get; set; }
    public List<Ticket> Tickets { get; set; }

    public void AgregarRol(Rol? rol)
    {
        if(rol == null)
        {
            var mensaje = "El rol no puede ser nulo";
            throw new ArgumentNullException(mensaje);
        }

        if(Roles.Any(r => string.Equals(r.Nombre, rol.Nombre, StringComparison.OrdinalIgnoreCase)))
        {
            var mensaje = "El usuario ya tiene ese rol";
            throw new ArgumentException(mensaje);
        }

        Roles.Add(rol);
    }

    public void AgregarTicket(Ticket? ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);

        if(Tickets.Any(t => t.CodigoQR == ticket.CodigoQR))
        {
            throw new ArgumentException("El usuario ya tiene ese ticket");
        }

        Tickets.Add(ticket);
    }
}
