namespace Dominio;

public class RolVisitante : Rol
{
    private DateTime _fechaNacimiento;
    private string? _nivelMembresia;
    private List<Visita>? _visitas;

    public RolVisitante()
        : base(nameof(RolVisitante))
    {
    }

    public RolVisitante(DateTime fechaNacimiento, string nivelMembresia)
        : base("RolVisitante")
    {
        NivelMembresia = nivelMembresia;
        FechaNacimiento = fechaNacimiento;
        _visitas = new List<Visita>();
    }

    public DateTime FechaNacimiento
    {
        get => _fechaNacimiento;
        set
        {
            if(value >= DateTime.Today)
            {
                var mensaje = "La fecha de nacimiento debe ser menor a la fecha actual";
                throw new ArgumentException(mensaje);
            }

            _fechaNacimiento = value;
        }
    }

    public string? NivelMembresia
    {
        get => _nivelMembresia;
        set
        {
            if(value == null)
            {
                var mensaje = "El nivel de membresia no puede ser nulo";
                throw new ArgumentNullException(mensaje);
            }

            if(!(value.Equals("Estándar") || value.Equals("VIP") || value.Equals("Premium")))
            {
                var mensaje = "El nivel de membresia solo puede ser Estándar, VIP o Premium";
                throw new ArgumentException(mensaje);
            }

            _nivelMembresia = value;
        }
    }

    public List<Visita> Visita
    {
        get => _visitas;
        set
        {
            _visitas = value;
        }
    }
}
