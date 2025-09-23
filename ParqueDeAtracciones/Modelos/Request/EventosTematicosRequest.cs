using Dominio;

namespace Modelos.Request;

public class EventosTematicosRequest
{
    public string Nombre { get; set; }

    public DateTime FechaHora { get; set; }

    public int Aforo { get; set; }

    public int CostoAdicional { get; set; }

    public List<Atraccion>? Atracciones { get; set; }

    public EventosTematicosRequest(string nombre, DateTime fechaHora, int aforo, int costoAdicional,
        List<Atraccion>? atracciones)
    {
        Nombre = nombre;
        FechaHora = fechaHora;
        Aforo = aforo;
        CostoAdicional = costoAdicional;
        Atracciones = atracciones;
    }

    public EventoTematico ToEntity()
    {
        return new EventoTematico(Nombre, FechaHora, Aforo, CostoAdicional);
    }
}
