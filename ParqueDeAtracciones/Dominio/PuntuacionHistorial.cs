namespace Dominio;

public class PuntuacionHistorial
{
    private Guid? _id;
    private Guid _usuarioId;
    private DateTime _fechaHora;
    private string? _origen;
    private string? _detalle;
    private int _puntos;
    private string? _estrategiaNombre;

    public PuntuacionHistorial()
    {
    }

    public PuntuacionHistorial(Guid usuarioId, DateTime fechaHora, string origen, string detalle, int puntos,
        string estrategiaNombre)
    {
        Id = Guid.NewGuid();
        UsuarioId = usuarioId;
        FechaHora = fechaHora;
        Origen = origen;
        Detalle = detalle;
        Puntos = puntos;
        EstrategiaNombre = estrategiaNombre;
    }

    public Guid Id
    {
        get => (Guid)_id!;
        set => _id = value;
    }

    public Guid UsuarioId
    {
        get => _usuarioId;
        set
        {
            if(value == Guid.Empty)
            {
                throw new ArgumentException("El ID de usuario no puede ser vacío.");
            }

            _usuarioId = value;
        }
    }

    public DateTime FechaHora
    {
        get => _fechaHora;
        set
        {
            if(value == default)
            {
                throw new ArgumentException("La fecha y hora no pueden ser el valor por defecto.");
            }

            _fechaHora = value;
        }
    }

    public string Origen
    {
        get => _origen!;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException("El origen no puede ser nulo ni vacío.");
            }

            _origen = value;
        }
    }

    public string Detalle
    {
        get => _detalle!;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _detalle = value;
        }
    }

    public int Puntos
    {
        get => _puntos;
        set
        {
            // Pueden ser negativos (por canje), pero no 0.
            if(value == 0)
            {
                throw new ArgumentException("Los puntos no pueden ser 0.");
            }

            _puntos = value;
        }
    }

    public string EstrategiaNombre
    {
        get => _estrategiaNombre!;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException("El nombre de la estrategia no puede ser nulo ni vacío.");
            }

            _estrategiaNombre = value;
        }
    }
}
