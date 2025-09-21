using Dominio;

namespace Modelos.Response;

public class AtraccionResponse
{
    public AtraccionResponse(Atraccion atraccion){}
    public AtraccionResponse(){}
    public string? Nombre { get; set; }
    public string? Tipo { get; set; }
    public string? Descripcion { get; set; }
    public int CapacidadMaxima { get; set; }
    public int EdadMinima { get; set; }
    public DateTime FechaCreado { get; set; }
    public int AforoActual { get; set; }
    public int CantIncidencias { get; set; }
}
