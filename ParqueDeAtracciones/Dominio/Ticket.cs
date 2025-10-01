namespace Dominio;

public class Ticket
{
    private string _tipo;
    private DateTime _fechaDeVisita;
    public Ticket()
    {
        _tipo = "General";
    }

    public string Tipo
    {
        get => _tipo;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException("el tipo no puede ser nulo o vacio");
            }

            var tiposPosibles = new[] { "General", "Evento Especial" };
            if(!tiposPosibles.Contains(value))
            {
                throw new ArgumentException("El tipo no puede ser uno distinto a: General");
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
}
