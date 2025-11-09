using Dominio;

namespace Modelos.Request;

public class IncidenciaRequest(
    string? nombre,
    string descripcion,
    int duracionMinutos,
    DateTime fechaHoraInicio,
    Guid atraccionId)
{
    public string? Nombre { get; set; } = nombre;
    public string Descripcion { get; set; } = descripcion;
    public DateTime FechaHoraInicio { get; set; } = fechaHoraInicio;
    public int DuracionMinutos { get; set; } = duracionMinutos;
    public Guid AtraccionId { get; set; } = atraccionId;

    public Incidencia ToEntity()
    {
        return new Incidencia(Nombre, Descripcion, DuracionMinutos, FechaHoraInicio, AtraccionId);
    }
}
