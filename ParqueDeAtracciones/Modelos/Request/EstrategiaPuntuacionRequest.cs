using Dominio;
using EstrategiaPorAtraccion;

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
    public string? PluginTypeFullName { get; set; }

    public EstrategiaPuntuacion ToEntity()
    {
        return TipoEstrategia switch
        {
            "PorAtraccion" => new PuntuacionPorAtraccion(),
            "PorEvento" => PuntosBase.HasValue && Multiplicador.HasValue
                ? new PuntuacionPorEvento(PuntosBase.Value, Multiplicador.Value)
                : new PuntuacionPorEvento(),
            "PorCombo" => throw new InvalidOperationException(
                "La estrategia PorCombo se construye en el Controller porque requiere resolver AtraccionesIds."),
            _ => throw new ArgumentException($"Tipo de estrategia no válido: {TipoEstrategia}")
        };
    }
}
