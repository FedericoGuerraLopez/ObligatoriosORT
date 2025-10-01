namespace Dominio;

public class Ticket
{
    private Guid _id;
    private string _tipo;
    private DateTime _fechaDeVisita;
    public Ticket()
    {
        _id = Guid.NewGuid();
        _tipo = "General";
        _fechaDeVisita = DateTime.Now;
    }

    public Guid Id
    {
        get => _id;
        set => _id = value;
    }

    public string Tipo
    {
        get => _tipo;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException("El tipo no puede ser nulo o vacio");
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
