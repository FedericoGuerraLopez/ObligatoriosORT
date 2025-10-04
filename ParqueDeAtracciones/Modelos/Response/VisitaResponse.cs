namespace Modelos.Response;

public class VisitaResponse
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public Guid AtraccionId { get; set; }
    public DateTime FechaVisita { get; set; }
}
