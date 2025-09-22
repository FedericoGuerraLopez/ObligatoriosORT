using Dominio;

namespace Modelos.Response;

public class AtraccionResponse
{
    public AtraccionResponse(Atraccion atraccion)
    {
        Nombre = atraccion.Nombre;
        Tipo = atraccion.Tipo;
        EdadMinima = atraccion.EdadMinima;
        AforoActual = atraccion.AforoActual;
        CapacidadMaxima = atraccion.CapacidadMaxima;
        Descripcion = atraccion.Descripcion;
        CantIncidencias = atraccion.CantidadIncidencias;
        FechaCreado = DateTime.Now;
    }

    public AtraccionResponse()
    {
    }

    // ReSharper disable UnusedAutoPropertyAccessor.Global
    public string? Nombre { get; set; }
    public string? Tipo { get; set; }
    public string? Descripcion { get; set; }
    public int CapacidadMaxima { get; set; }
    public int EdadMinima { get; set; }
    public DateTime FechaCreado { get; set; }
    public int AforoActual { get; set; }
    public int CantIncidencias { get; set; }
}
