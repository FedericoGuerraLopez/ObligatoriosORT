namespace Dominio;

public class Recompensa
{
    private Guid? _id;
    private string? _nombre;
    private string? _descripcion;
    private int _costoPuntos;
    private int _cantidadDisponible;
    private string? _nivelMembresiaRequerido;

    public Recompensa()
    {
        Id = Guid.NewGuid();
        Nombre = "Recompensa1";
        Descripcion = "Descripcion1";
        CostoPuntos = 10;
        CantidadDisponible = 0;
        NivelMembresiaRequerido = null; // sin requisito por defecto
    }

    public Recompensa(string? nombre, int costoPuntos, int cantidadDisponible, string? descripcion,
        string? nivelMembresiaRequerido)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
        Descripcion = descripcion;
        CostoPuntos = costoPuntos;
        CantidadDisponible = cantidadDisponible;
        NivelMembresiaRequerido = nivelMembresiaRequerido;
    }

    public Guid Id
    {
        get => (Guid)_id!;
        set => _id = value;
    }

    public string Nombre
    {
        get => _nombre!;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException("El nombre no puede ser nulo ni vacío.");
            }

            _nombre = value;
        }
    }

    public string Descripcion
    {
        get => _descripcion!;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException("La descripción no puede ser nula ni vacía.");
            }

            _descripcion = value;
        }
    }

    public int CostoPuntos
    {
        get => _costoPuntos;
        set
        {
            if(value <= 0)
            {
                throw new ArgumentException("El costo en puntos debe ser mayor a 0.");
            }

            _costoPuntos = value;
        }
    }

    public int CantidadDisponible
    {
        get => _cantidadDisponible;
        set
        {
            if(value < 0)
            {
                throw new ArgumentException("La cantidad disponible no puede ser menor a 0.");
            }

            _cantidadDisponible = value;
        }
    }

    public string? NivelMembresiaRequerido
    {
        get => _nivelMembresiaRequerido!;
        set
        {
            _nivelMembresiaRequerido = value;
        }
    }
}
