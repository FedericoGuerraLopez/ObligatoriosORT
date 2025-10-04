namespace Dominio;

public class Ticket
{
    private Guid _id;
    private string? _tipo;
    private DateTime _fechaDeVisita;
    private EventoTematico? _eventoTematico;

    public Ticket()
    {
        _id = Guid.NewGuid();
        _tipo = "General";
        _fechaDeVisita = DateTime.Now;
        _eventoTematico = null;
    }

    public Ticket(string? tipo, DateTime fechaDeVisita, EventoTematico? eventoTematico)
    {
        Id = Guid.NewGuid();
        EventoTematico = eventoTematico;
        Tipo = tipo!;
        FechaDeVisita = fechaDeVisita;
    }

    public Guid Id
    {
        get => _id;
        private set => _id = value;
    }

    public string Tipo
    {
        get => _tipo!;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException(value);
            }

            var tiposPosibles = new[] { "General", "Evento Especial" };
            if(!tiposPosibles.Contains(value))
            {
                throw new ArgumentException("El tipo no puede ser uno distinto a: General o Evento Especial");
            }

            if(value == "Evento Especial" && _eventoTematico == null)
            {
                throw new InvalidOperationException(
                    "Debe asignar un EventoTematico antes de cambiar el tipo a Evento Especial");
            }

            if(value == "General" && _eventoTematico != null)
            {
                throw new InvalidOperationException(
                    "Un ticket de tipo General no puede tener un EventoTematico asignado");
            }

            _tipo = value;
        }
    }

    public DateTime FechaDeVisita
    {
        get => _fechaDeVisita;
        set
        {
            if(value == default)
            {
                throw new ArgumentException("La fecha de visita no puede ser valor default.");
            }

            _fechaDeVisita = value;
        }
    }

    public EventoTematico? EventoTematico
    {
        get => _eventoTematico;
        set =>
            _eventoTematico = _tipo switch
            {
                "General" when value != null => throw new InvalidOperationException(
                    "Un ticket de tipo General no puede tener un EventoTematico asignado"),
                "Evento Especial" when value == null => throw new InvalidOperationException(
                    "Un ticket de tipo Evento Especial debe tener un EventoTematico asignado"),
                _ => value
            };
    }
}
