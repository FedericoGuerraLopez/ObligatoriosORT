namespace Dominio;

public class EventoTematico
{
    private string? _nombre;

    private DateTime _fechaHora;

    private int _aforo;

    private int _costoAdicional;

    private List<Atraccion>? _atracciones;

    public EventoTematico()
    {
        _nombre = "humo de ruglio";
        _fechaHora = DateTime.Now;
        _aforo = 1;
        _costoAdicional = 200;
        _atracciones = new List<Atraccion>();
    }

    public EventoTematico(string? nombre, DateTime fechaHora, int aforo, int costoAdicional)
    {
        _nombre = nombre;
        _fechaHora = fechaHora;
        _aforo = aforo;
        _costoAdicional = costoAdicional;
        _atracciones = new List<Atraccion>();
    }

    public string? Nombre
    {
        get => _nombre;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException();
            }

            _nombre = value;
        }
    }

    public DateTime FechaHora
    {
        get => _fechaHora;
        set
        {
            if(value == default(DateTime))
            {
                throw new ArgumentException("El fecha hora no puede ser vacio.");
            }

            _fechaHora = value;
        }
    }

    public int Aforo
    {
        get => _aforo;
        set
        {
            if(value <= 0)
            {
                throw new ArgumentException("La aforo tiene que ser mayor a 0");
            }

            _aforo = value;
        }
    }

    public int CostoAdicional
    {
        get => _costoAdicional;
        set
        {
            if(value <= 0)
            {
                throw new ArgumentException("el costo adicional tiene que ser mayor a 0");
            }

            _costoAdicional = value;
        }
    }

    public List<Atraccion>? Atracciones
    {
        get => _atracciones;
        set
        {
            _atracciones = value;
        }
    }

    public void AgregarAtraccion(Atraccion? atraccion)
    {
        ArgumentNullException.ThrowIfNull(atraccion);
        if(_atracciones != null && _atracciones.Any(a => a.Nombre == atraccion.Nombre))
        {
            throw new ArgumentException("La atracción ya está incluida en el evento.");
        }

        if(_atracciones != null)
        {
            _atracciones.Add(atraccion);
        }
    }

    public bool ListaAtraccionesEsVacia()
    {
        return _atracciones != null && _atracciones.Count == 0;
    }
}
