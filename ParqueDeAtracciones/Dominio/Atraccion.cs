namespace Dominio;

public class Atraccion
{
    private int _aforoActual;
    private int _cantidadIncidencias;
    private int _capacidadMaxima;
    private string? _descripcion;
    private int _edadMinima;
    private Guid? _id;
    private string? _nombre;
    private string? _tipo;

    public Atraccion()
    {
        _id = Guid.NewGuid();
        _nombre = "Atraccion1";
        _tipo = "Montaña rusa";
        _descripcion = "Descripcion1";
        _edadMinima = 15;
        _capacidadMaxima = 15;
        _aforoActual = 5;
        _cantidadIncidencias = 0;
    }

    public Atraccion(string? nombre, string? tipo, int edadMinima, int aforoActual, int capacidadMaxima,
        string? descripcion, int cantidadIncidencias)
    {
        _id = Guid.NewGuid();
        _nombre = nombre;
        _tipo = tipo;
        _edadMinima = edadMinima;
        _capacidadMaxima = capacidadMaxima;
        _aforoActual = aforoActual;
        _descripcion = descripcion;
        _cantidadIncidencias = cantidadIncidencias;
    }

    public Guid Id
    {
        get => (Guid)_id!;
        set => _id = value;
    }

    public string Nombre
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

    public string Descripcion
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

    public int CantidadIncidencias
    {
        get => _cantidadIncidencias;
        set
        {
            if(value < 0)
            {
                throw new ArgumentException("La cantidad de incidencias no puede ser menor a 0");
            }

            _cantidadIncidencias = value;
        }
    }
}
