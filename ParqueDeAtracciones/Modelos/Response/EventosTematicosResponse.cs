using Dominio;

namespace Modelos.Response;

public class EventosTematicosResponse(EventoTematico obtenerEventoTematico)
{
    public Guid Id { get; set; } = obtenerEventoTematico.Id;
    public string? Nombre { get; set; } = obtenerEventoTematico.Nombre;

    public DateTime FechaHora { get; set; } = obtenerEventoTematico.FechaHora;

    public int Aforo { get; set; } = obtenerEventoTematico.Aforo;

    public int CostoAdicional { get; set; } = obtenerEventoTematico.CostoAdicional;

    public List<AtraccionResponse> Atracciones { get; set; } =
        ConvertirAtraccionesAResponse(obtenerEventoTematico.Atracciones);

    private static List<AtraccionResponse> ConvertirAtraccionesAResponse(List<Atraccion> atracciones)
    {
        return atracciones.Select(a => new AtraccionResponse(a)).ToList();
    }
}
