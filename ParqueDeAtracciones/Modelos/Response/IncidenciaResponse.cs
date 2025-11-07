using Dominio;

namespace Modelos.Response;

public class IncidenciaResponse(Incidencia incidencia)
{
    public Guid Id { get; set; } = incidencia.Id;
    public string? Nombre { get; set; } = incidencia.Nombre;
    public string Descripcion { get; set; } = incidencia.Descripcion!;
    public DateTime FechaHoraInicio { get; set; } = incidencia.FechaHoraInicio;
    public int DuracionMinutos { get; set; } = incidencia.Duracion;
    public Guid AtraccionId { get; set; } = incidencia.AtraccionId;
    public DateTime FechaHoraFin { get; set; } = incidencia.ObtenerFechaHoraFin();
}
