namespace Dominio;

public class Incidencia
{
    private string _nombre;
    private string _descripcion;
    public Incidencia()
    {
        _nombre = "Mantenimiento";
        _descripcion = "Descripcion";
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

    public string Descripcion
    {
        get => _descripcion;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                var mensaje = "La descripcion no puede ser nulo ni vacio.";
                throw new ArgumentNullException(mensaje);
            }
        }
    }
}
