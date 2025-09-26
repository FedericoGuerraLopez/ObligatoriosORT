namespace Dominio;

public class RolVisitante : Rol
{
    private DateTime _fechaNacimiento;
    public RolVisitante()
        : base(nameof(RolVisitante))
    {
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
}
