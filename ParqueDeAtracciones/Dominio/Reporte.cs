namespace Dominio;

public class Reporte
{
    public Guid AtraccionId { get; set; }
    public string NombreAtraccion { get; set; } = string.Empty;
    public int CantidadVisitas { get; set; }
}
