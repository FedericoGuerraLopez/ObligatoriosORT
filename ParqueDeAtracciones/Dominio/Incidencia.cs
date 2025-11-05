namespace Dominio;

public class Incidencia
{
    private string _nombre;
    public Incidencia()
    {
        _nombre = "Mantenimiento";
    }

    public string Nombre
    {
        get => _nombre;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                var mensaje = "El nombre no puede ser nulo ni vacio.";
                throw new ArgumentNullException(mensaje);
            }
        }
    }
}
