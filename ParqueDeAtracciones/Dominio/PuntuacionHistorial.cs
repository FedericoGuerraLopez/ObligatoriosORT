namespace Dominio;

public class PuntuacionHistorial
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public DateTime FechaHora { get; set; }
    public string Origen { get; set; } = string.Empty;
    public string Detalle { get; set; } = string.Empty;
    public int Puntos { get; set; }
    public string EstrategiaNombre { get; set; } = string.Empty;
}
