using System.Text.Json.Serialization;

namespace Modelos.Request;

public class RolRequest
{
    [JsonConstructor]
    public RolRequest()
    {
    }

    public RolRequest(string nombre, DateTime? fecha, string? membresia)
    {
        Nombre = nombre;
        Fecha = fecha;
        NivelMembresia = membresia;
    }

    public string Nombre { get; set; } = string.Empty;
    public DateTime? Fecha { get; set; }
    public string? NivelMembresia { get; set; }
}
