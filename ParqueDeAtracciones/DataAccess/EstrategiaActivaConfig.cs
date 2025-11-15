namespace DataAccess;

public class EstrategiaActivaConfig
{
    public int Id { get; set; } = 1;

    public string TipoEstrategia { get; set; } = "PorAtraccion";

    public string IdentificadorEstrategia { get; set; } = "PorAtraccion";

    public string? ConfiguracionJson { get; set; }

    public DateTime ActualizadoEn { get; set; } = DateTime.Now;
}
