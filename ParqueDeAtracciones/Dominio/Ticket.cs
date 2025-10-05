namespace Dominio;

public class Ticket
{
    private DateTime _fechaDeVisita;
    private string? _tipo;

    public Ticket()
    {
        Id = Guid.NewGuid();
        _tipo = "General";
        _fechaDeVisita = DateTime.Now;
        EventoTematico = null;
    }

    public Ticket(string? tipo, DateTime fechaDeVisita, EventoTematico? eventoTematico)
    {
        Id = Guid.NewGuid();
        EventoTematico = eventoTematico;
        Tipo = tipo!;
        FechaDeVisita = fechaDeVisita;
    }

    public Guid Id { get; private set; }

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

    public EventoTematico? EventoTematico { get; set; }
}
