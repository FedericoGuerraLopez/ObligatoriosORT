namespace Dominio;

public class Atraccion
{
    private int _aforoActual;
    private int _capacidadMaxima;
    private string? _descripcion;
    private int _edadMinima;
    private Guid? _id;
    private string? _nombre;
    private string? _tipo;

    public Atraccion()
    {
        Id = Guid.NewGuid();
        Nombre = "Atraccion1";
        Tipo = "Montaña rusa";
        Descripcion = "Descripcion1";
        EdadMinima = 15;
        CapacidadMaxima = 15;
        AforoActual = 5;
        Incidencias = [];
    }

    public Atraccion(string? nombre, string? tipo, int edadMinima, int aforoActual, int capacidadMaxima,
        string? descripcion, List<Incidencia> incidencias)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
        Tipo = tipo!;
        EdadMinima = edadMinima;
        CapacidadMaxima = capacidadMaxima;
        AforoActual = aforoActual;
        Descripcion = descripcion;
        Incidencias = incidencias;
    }

    public Guid Id
    {
        get => (Guid)_id!;
        set => _id = value;
    }

    public string? Nombre
    {
        get => _nombre!;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                var mensaje = "El nombre no puede ser nulo ni vacio.";
                throw new ArgumentNullException(mensaje);
            }

            _nombre = value;
        }
    }

    public string Tipo
    {
        get => _tipo!;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                var mensaje = "El tipo no puede ser nulo ni vacio.";
                throw new ArgumentNullException(mensaje);
            }

            var tiposPosibles = new[] { "Montaña rusa", "Simulador", "Espectaculo", "Zona interactiva" };
            if(!tiposPosibles.Contains(value))
            {
                throw new ArgumentException(
                    "El tipo no puede ser uno distinto a: Montaña rusa, Simulador, Espectaculo, Zona interactiva.");
            }

            _tipo = value;
        }
    }

    public string? Descripcion
    {
        get => _descripcion!;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                var mensaje = "La descripcion no puede ser nula ni vacia.";
                throw new ArgumentNullException(mensaje);
            }

            _descripcion = value;
        }
    }

    public int EdadMinima
    {
        get => _edadMinima;
        set
        {
            if(value <= 0)
            {
                throw new ArgumentException("La edad tiene que ser mayor a 0");
            }

            if(value > 100)
            {
                throw new ArgumentException("La edad tiene que ser menor a 100");
            }

            _edadMinima = value;
        }
    }

    public int CapacidadMaxima
    {
        get => _capacidadMaxima;
        set
        {
            if(value < 1)
            {
                throw new ArgumentException("La capacidad maxima tiene que ser mayor 0");
            }

            _capacidadMaxima = value;
        }
    }

    public int AforoActual
    {
        get => _aforoActual;
        set
        {
            if(value < 0)
            {
                throw new ArgumentException("El aforo actual no puede ser menor a 0");
            }

            if(value > _capacidadMaxima)
            {
                throw new ArgumentException("el aforo no puede ser mayor a la capacidad maxima");
            }

            _aforoActual = value;
        }
    }

    public List<Incidencia> Incidencias { get; set; }

    public void AgregarIncidencia(Incidencia incidencia)
    {
        Incidencias.Add(incidencia);
    }

    public bool TieneIncidenciaActiva(DateTime fechaHoraConsulta)
    {
        return Incidencias.Any(i => i.EstaActiva(fechaHoraConsulta));
    }

    public List<Incidencia> ObtenerIncidenciasActivas(DateTime fechaHoraConsulta)
    {
        return Incidencias.Where(i => i.EstaActiva(fechaHoraConsulta)).ToList();
    }
}
