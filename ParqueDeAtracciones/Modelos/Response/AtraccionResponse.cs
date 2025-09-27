using Dominio;

namespace Modelos.Response;

public class AtraccionResponse(Atraccion atraccion)
{
    public string? Nombre { get; set; } = atraccion.Nombre;
    public string? Tipo { get; set; } = atraccion.Tipo;
    public string? Descripcion { get; set; } = atraccion.Descripcion;
    public int CapacidadMaxima { get; set; } = atraccion.CapacidadMaxima;
    public int EdadMinima { get; set; } = atraccion.EdadMinima;
    public DateTime FechaCreado { get; set; } = DateTime.Now;
    public int AforoActual { get; set; } = atraccion.AforoActual;
    public int CantIncidencias { get; set; } = atraccion.CantidadIncidencias;
}
