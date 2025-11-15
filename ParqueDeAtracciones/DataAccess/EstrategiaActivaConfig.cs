namespace DataAccess;

/// <summary>
/// Configuración de la estrategia activa.
/// No persiste la estrategia completa, solo su identificador.
/// </summary>
public class EstrategiaActivaConfig
{
    public int Id { get; set; } = 1;

    public string TipoEstrategia { get; set; } = "PorAtraccion";

    public string IdentificadorEstrategia { get; set; } = "PorAtraccion";

    /// <summary>
    /// Configuración JSON para estrategias que lo requieran
    /// Ejemplo PorCombo: {"PuntosBonificacion": 120, "VentanaMinutos": 15, "AtraccionesIds": [...]}
    /// </summary>
    public string? ConfiguracionJson { get; set; }

    public DateTime ActualizadoEn { get; set; } = DateTime.Now;
}
