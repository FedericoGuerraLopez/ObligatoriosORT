using Dominio;

namespace Modelos.Request;

public class EventosTematicosRequest(
    string nombre,
    DateTime fechaHora,
    int aforo,
    int costoAdicional,
    List<AtraccionRequest> atracciones)
{
    public string Nombre { get; set; } = nombre;

    public DateTime FechaHora { get; set; } = fechaHora;

    public int Aforo { get; set; } = aforo;

    public int CostoAdicional { get; set; } = costoAdicional;

    public List<AtraccionRequest> Atracciones { get; set; } = atracciones;

    public EventoTematico ToEntity()
    {
        var lista = Atracciones.Select(atraccion => atraccion.ToEntity()).ToList();
        var evento = new EventoTematico(Nombre, FechaHora, Aforo, CostoAdicional);
        foreach(Atraccion atraccion in lista)
        {
            evento.AgregarAtraccion(atraccion);
        }

        return evento;
    }
}
