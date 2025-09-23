using Dominio;

namespace Modelos.Response;

public class EventosTematicosResponse
{
    public EventosTematicosResponse(EventoTematico obtenerEventoTematico)
    {
        Nombre = obtenerEventoTematico.Nombre;
        FechaHora = obtenerEventoTematico.FechaHora;
        Aforo = obtenerEventoTematico.Aforo;
        CostoAdicional = obtenerEventoTematico.CostoAdicional;
        Atracciones = obtenerEventoTematico.Atracciones;
    }

    public string? Nombre { get; set; }

    public DateTime FechaHora { get; set; }

    public int Aforo { get; set; }

    public int CostoAdicional { get; set; }

    public List<Atraccion>? Atracciones { get; set; }
}
