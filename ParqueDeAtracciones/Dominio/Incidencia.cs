namespace Dominio;

public class Incidencia
{
    private Guid _id;
    private string? _nombre;
    private string? _descripcion;
    private int _duracion;
    private DateTime _fechaHoraInicio;
    private Guid? _atraccionId;
    public Incidencia()
    {
        _id = Guid.NewGuid();
        _nombre = "Mantenimiento";
        _descripcion = "Descripcion";
        _duracion = 30;
        _fechaHoraInicio = DateTime.Now;
    }

    public Incidencia(string? nombre, string? descripcion, int duracion, DateTime fechaHoraInicio, Guid atraccionId)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
        Descripcion = descripcion;
        Duracion = duracion;
        FechaHoraInicio = fechaHoraInicio;
        AtraccionId = atraccionId;
    }

    public Guid Id
    {
        get => (Guid)_id!;
        set => _id = value;
    }

    public string? Nombre
    {
        get => _nombre;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                var mensaje = "El nombre no puede ser nulo ni vacio.";
                throw new ArgumentNullException(mensaje);
            }

            _nombre = value;
        }
    }

    public string? Descripcion
    {
        get => _descripcion;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                var mensaje = "La descripcion no puede ser nulo ni vacio.";
                throw new ArgumentNullException(mensaje);
            }

            _descripcion = value;
        }
    }

    public int Duracion
    {
        get => _duracion;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("La duración debe ser mayor a 0 minutos.");
            }

            _duracion = value;
        }
    }

    public DateTime FechaHoraInicio
    {
        get => _fechaHoraInicio;
        set => _fechaHoraInicio = value;
    }

    public Guid AtraccionId
    {
        get => (Guid)_atraccionId!;
        set => _atraccionId = value;
    }

    public bool EstaActiva(DateTime fechaHoraConsulta)
    {
        var fechaHoraFin = FechaHoraInicio.AddMinutes(_duracion);
        return fechaHoraConsulta >= FechaHoraInicio && fechaHoraConsulta < fechaHoraFin;
    }

    public DateTime ObtenerFechaHoraFin()
    {
        return FechaHoraInicio.AddMinutes(_duracion);
    }
}
