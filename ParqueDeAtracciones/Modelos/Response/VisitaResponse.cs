using Dominio;

namespace Modelos.Response;

public class VisitaResponse(Visita visita)
{
    public Guid UsuarioId { get; set; } = visita.UsuarioId;
    public Guid AtraccionId { get; set; } = visita.AtraccionId;
    public DateTime FechaVisita { get; set; } = visita.FechaVisita;
    public bool Salio { get; set; } = visita.Salio;
}
