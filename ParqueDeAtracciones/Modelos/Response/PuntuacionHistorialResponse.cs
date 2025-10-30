namespace Modelos.Response;

public class PuntuacionHistorialResponse
{
    public DateTime FechaHora { get; set; }
    public string Origen { get; set; } = string.Empty;
    public string Detalle { get; set; } = string.Empty;
    public int Puntos { get; set; }
    public string Estrategia { get; set; } = string.Empty;
}
