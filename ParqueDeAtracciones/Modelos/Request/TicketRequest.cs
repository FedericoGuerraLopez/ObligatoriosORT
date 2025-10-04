using Dominio;

namespace Modelos.Request;

public class TicketRequest(string tipo, DateTime fechaVisita, EventosTematicosRequest? eventosRequest)
{
    public string Tipo { get; set; } = tipo;
    public DateTime FechaVisita { get; set; } = fechaVisita;
    public EventosTematicosRequest? EventoRequest { get; set; } = eventosRequest;

    public Ticket ToEntity()
    {
        if(EventoRequest == null)
        {
            return new Ticket(Tipo, FechaVisita, null!);
        }

        EventoTematico evento = EventoRequest.ToEntity();
        var ticket = new Ticket(Tipo, FechaVisita, evento);
        return ticket;
    }
}
