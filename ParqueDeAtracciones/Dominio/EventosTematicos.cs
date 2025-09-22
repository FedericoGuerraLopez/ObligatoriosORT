namespace Dominio;

public class EventoTematico
{
    private Guid _eventoId;

    private string _nombre;

    private DateTime _fechaHora;

    private int _aforo;

    private int _costoAdicional;

    private List<Atraccion>? _atracciones;

    public EventoTematico()
    {
        Guid eventoId = Guid.NewGuid();
        _nombre = "humo de ruglio";
        _fechaHora = DateTime.Now;
        _aforo = 1;
        _costoAdicional = 200;
        _atracciones = new List<Atraccion>();
    }

    public EventoTematico(Guid eventoId, string nombre, DateTime fechaHora, int aforo, int costoAdicional,
        List<Atraccion>? atracciones)
    {
        _eventoId = eventoId;
        _nombre = nombre;
        _fechaHora = fechaHora;
        _aforo = aforo;
        _costoAdicional = costoAdicional;
        _atracciones = atracciones;
    }

    public string Nombre
    {
        get => _nombre;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException("El nombre no puede ser nulo ni vacio.");
            }

            _nombre = value;
        }
    }

    public DateTime FechaHora
    {
        get => _fechaHora;
        set
        {
            _fechaHora = value;
        }
    }

    public int Aforo
    {
        get => _aforo;
        set
        {
            _aforo = value;
        }
    }

    public int CostoAdicional
    {
        get => _costoAdicional;
        set
        {
            _costoAdicional = value;
        }
    }

    public List<Atraccion> Atracciones
    {
        get => _atracciones;
        set
        {
            _atracciones = value;
        }
    }

    public void AgregarAtraccion(Atraccion atraccion)
    {
        ArgumentNullException.ThrowIfNull(atraccion);
        _atracciones.Add(atraccion);
    }
}
