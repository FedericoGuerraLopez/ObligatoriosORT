namespace Dominio;

public class Ticket
{
    private string _tipo;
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
        }
    }
}
