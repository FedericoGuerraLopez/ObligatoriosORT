namespace Dominio;

public class Ticket
{
    private DateTime _fechaDeVisita;
    private string? _tipoEntrada;

    public Ticket()
    {
        CodigoQR = Guid.NewGuid();
        TipoEntrada = "General";
        FechaDeVisita = DateTime.Now;
        EventoTematico = null;
    }

    public Ticket(string? tipoEntrada, DateTime fechaDeVisita, EventoTematico? eventoTematico)
    {
        CodigoQR = Guid.NewGuid();
        EventoTematico = eventoTematico;
        TipoEntrada = tipoEntrada!;
        FechaDeVisita = fechaDeVisita;
    }

    public Guid CodigoQR { get; set; }

    public string TipoEntrada
    {
        get => _tipoEntrada!;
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

            _tipoEntrada = value;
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
