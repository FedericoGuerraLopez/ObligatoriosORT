namespace Modelos.Request;

public class RolRequest(string nombre, DateTime? fecha, string? membresia)
{
    public string Nombre { get; set; } = nombre;
    public DateTime? Fecha { get; set; } = fecha;
    public string? NivelMembresia { get; set; } = membresia;
}
