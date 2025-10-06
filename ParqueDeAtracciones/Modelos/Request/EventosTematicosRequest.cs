using Dominio;

namespace Modelos.Request;

public class EventosTematicosRequest
{
    public string Nombre { get; set; }
    public DateTime FechaHora { get; set; }
    public int Aforo { get; set; }
    public int CostoAdicional { get; set; }
    public List<Guid> AtraccionesIds { get; set; }

    public EventosTematicosRequest(
        string nombre,
        DateTime fechaHora,
        int aforo,
        int costoAdicional,
        List<Guid> atraccionesIds)
    {
        Nombre = nombre;
        FechaHora = fechaHora;
        Aforo = aforo;
        CostoAdicional = costoAdicional;
        AtraccionesIds = atraccionesIds;
    }

    public EventoTematico ToEntity()
    {
        return new EventoTematico(Nombre, FechaHora, Aforo, CostoAdicional);
    }
}
