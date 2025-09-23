using Dominio;

namespace Modelos.Request;

public class EventosTematicosRequest(
    string nombre,
    DateTime fechaHora,
    int aforo,
    int costoAdicional,
    List<Atraccion>? atracciones)
{
    public string Nombre { get; set; } = nombre;

    public DateTime FechaHora { get; set; } = fechaHora;

    public int Aforo { get; set; } = aforo;

    public int CostoAdicional { get; set; } = costoAdicional;

    public List<Atraccion>? Atracciones { get; set; } = atracciones;

    public EventoTematico ToEntity()
    {
        return new EventoTematico(Nombre, FechaHora, Aforo, CostoAdicional);
    }
}
