namespace Dominio;

public class Reporte
{
    private Guid _atraccionId;
    private string? _nombreAtraccion;
    private int _cantidadVisitas;

    public Reporte()
    {
    }

    public Reporte(Guid atraccionId, string nombreAtraccion, int cantidadVisitas)
    {
        AtraccionId = atraccionId;
        NombreAtraccion = nombreAtraccion;
        CantidadVisitas = cantidadVisitas;
    }

    public Guid AtraccionId
    {
        get => _atraccionId;
        set
        {
            if (value == Guid.Empty)
            {
                throw new ArgumentException("El AtraccionId no puede ser Guid.Empty.");
            }

            _atraccionId = value;
        }
    }

    public string NombreAtraccion
    {
        get => _nombreAtraccion!;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException("El nombre de la atracción no puede ser nulo ni vacío.");
            }

            _nombreAtraccion = value;
        }
    }

    public int CantidadVisitas
    {
        get => _cantidadVisitas;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("La cantidad de visitas no puede ser menor a 0.");
            }

            _cantidadVisitas = value;
        }
    }
}
