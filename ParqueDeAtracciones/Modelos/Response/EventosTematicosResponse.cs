using Dominio;

namespace Modelos.Response;

public class EventosTematicosResponse(EventoTematico obtenerEventoTematico)
{
    public string? Nombre { get; set; } = obtenerEventoTematico.Nombre;

    public DateTime FechaHora { get; set; } = obtenerEventoTematico.FechaHora;

    public int Aforo { get; set; } = obtenerEventoTematico.Aforo;

    public int CostoAdicional { get; set; } = obtenerEventoTematico.CostoAdicional;

    public List<Atraccion>? Atracciones { get; set; } = obtenerEventoTematico.Atracciones;
}
