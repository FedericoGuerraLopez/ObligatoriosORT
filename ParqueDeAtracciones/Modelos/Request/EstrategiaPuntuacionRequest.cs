using Dominio;

namespace Modelos.Request;
public class EstrategiaPuntuacionRequest
{
    public Guid? AtraccionId { get; set; }
    public Guid? UsuarioId { get; set; }
    public string? TipoEstrategia { get; set; }
    public int? PuntosBase { get; set; }
    public double? Multiplicador { get; set; }

    public int? PuntosBonificacion { get; set; }
    public int? VentanaMinutos { get; set; }
    public List<Guid>? AtraccionesIds { get; set; }

    public EstrategiaPuntuacion ToEntity()
    {
        return TipoEstrategia switch
        {
            "PorAtraccion" => new PuntuacionPorAtraccion(),

            "PorEvento" => PuntosBase.HasValue && Multiplicador.HasValue
                ? new PuntuacionPorEvento(PuntosBase.Value, Multiplicador.Value)
                : new PuntuacionPorEvento(),

            "PorCombo" => CrearPuntuacionPorCombo(),

            _ => throw new ArgumentException($"Tipo de estrategia no válido: {TipoEstrategia}")
        };
    }

    private PuntuacionPorCombo CrearPuntuacionPorCombo()
    {
        if (AtraccionesIds == null || AtraccionesIds.Count == 0)
        {
            throw new ArgumentException("Se requieren atracciones para la estrategia PorCombo");
        }

        var atracciones = new List<Atraccion>();

        if (PuntosBonificacion.HasValue && VentanaMinutos.HasValue)
        {
            return new PuntuacionPorCombo(PuntosBonificacion.Value, VentanaMinutos.Value, atracciones);
        }

        if (PuntosBonificacion.HasValue)
        {
            return new PuntuacionPorCombo(PuntosBonificacion.Value, 15, atracciones);
        }

        if (VentanaMinutos.HasValue)
        {
            return new PuntuacionPorCombo(120, VentanaMinutos.Value, atracciones);
        }

        return new PuntuacionPorCombo(120, 15, atracciones);
    }
}
