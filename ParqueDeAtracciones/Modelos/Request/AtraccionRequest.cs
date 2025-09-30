using Dominio;

namespace Modelos.Request;

public class AtraccionRequest
{
    public AtraccionRequest(string? nombre, string? tipo, string? descripcion, int capacidadMaxima, int edadMinima,
        int aforoActual, int cantidadCantIncidencias)
    {
        Nombre = nombre;
        Tipo = tipo;
        Descripcion = descripcion;
        CapacidadMaxima = capacidadMaxima;
        EdadMinima = edadMinima;
        AforoActual = aforoActual;
        CantIncidencias = cantidadCantIncidencias;
    }

    public AtraccionRequest()
    {
    }

    public string? Nombre { get; set; }
    public string? Tipo { get; set; }
    public string? Descripcion { get; set; }
    public int CapacidadMaxima { get; set; }
    public int EdadMinima { get; set; }
    public int AforoActual { get; set; }
    public int CantIncidencias { get; }

    public Atraccion ToEntity()
    {
        return new Atraccion(Nombre, Tipo, EdadMinima, AforoActual, CapacidadMaxima, Descripcion, CantIncidencias);
    }
}
