namespace Dominio;

public class EventoTematico
{
    private int _aforo;

    private int _costoAdicional;

    private DateTime _fechaHora;
    private string _nombre;

    public EventoTematico()
    {
        Id = Guid.NewGuid();
        _nombre = "humo de ruglio";
        _fechaHora = DateTime.Now;
        _aforo = 1;
        _costoAdicional = 200;
        Atracciones = [];
    }

    public EventoTematico(string nombre, DateTime fechaHora, int aforo, int costoAdicional)
    {
        Id = Guid.NewGuid();
        _nombre = nombre;
        _fechaHora = fechaHora;
        _aforo = aforo;
        _costoAdicional = costoAdicional;
        Atracciones = [];
    }

    public Guid Id { get; set; }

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
            if(value == default)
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
            if(value < 0)
            {
                throw new ArgumentException("La aforo tiene que ser mayor o igual a 0");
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

    public List<Atraccion> Atracciones { get; set; }

    public void AgregarAtraccion(Atraccion? atraccion)
    {
        ArgumentNullException.ThrowIfNull(atraccion);
        if(Atracciones != null && Atracciones.Any(a => a.Nombre == atraccion.Nombre))
        {
            throw new ArgumentException("La atracción ya está incluida en el evento.");
        }

        if(Atracciones != null)
        {
            Atracciones.Add(atraccion);
        }
    }

    public bool ListaAtraccionesEsVacia()
    {
        return Atracciones.Count == 0;
    }

    public void ReducirAforo()
    {
        Aforo = _aforo - 1;
    }
}
