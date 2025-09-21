using System.Numerics;
using Dominio;

namespace Modelos.Request;

public class AtraccionRequest
{
    public string? Nombre { get; set; }
    public string? Tipo { get; set; }
    public string? Descripcion { get; set; }
    public int CapacidadMaxima { get; set; }
    public int EdadMinima { get; set; }
    public int AforoActual { get; set; }
    public int CantIncidencias { get; set; }

    public Atraccion ToEntity() => new Atraccion(Nombre,Tipo,EdadMinima,1,CapacidadMaxima,Descripcion,CantIncidencias);
}
