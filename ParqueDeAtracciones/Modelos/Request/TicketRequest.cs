using Dominio;

namespace Modelos.Request;

public class TicketRequest(string tipo, DateTime fechaVisita, EventosTematicosRequest? eventosRequest)
{
    private string Tipo { get; set; } = tipo;
    private DateTime FechaVisita { get; set; } = fechaVisita;
    private EventosTematicosRequest? EventoRequest { get; set; } = eventosRequest;

    public Ticket ToEntity()
    {
        if (EventoRequest != null)
        {
            var evento = EventoRequest.ToEntity();
            var ticket = new Ticket(Tipo, FechaVisita, evento);
            return ticket;
        }

        return new Ticket(Tipo, FechaVisita, null!);
    }
}
