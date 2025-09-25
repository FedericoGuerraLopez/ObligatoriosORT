namespace Modelos.Request;

public class RolRequest
{
    public RolRequest(string nombre, DateTime? fecha, string? membresia)
    {
        Nombre = nombre;
        Fecha = fecha;
        NivelMembresia = membresia;
    }

    public string Nombre { get; set; }
    public DateTime? Fecha { get; set; }
    public string? NivelMembresia { get; set; }
}
