namespace Dominio;

public class Atraccion
{
    private string _nombre;

    public Atraccion()
    {
        _nombre = "Atraccion1";
    }

    public Atraccion(string nombre)
    {
        _nombre = "Atraccion1";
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
}
