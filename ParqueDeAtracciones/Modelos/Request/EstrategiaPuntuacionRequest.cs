namespace Modelos.Request;
public class EstrategiaPuntuacionRequest
{
    public string TipoEstrategia { get; set; } = string.Empty;

    public int? PuntosBonificacion { get; set; }
    public int? VentanaMinutos { get; set; }
    public List<Guid>? AtraccionesIds { get; set; }

    public int? PuntosBase { get; set; }
    public double? Multiplicador { get; set; }
}
