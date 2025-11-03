using Dominio;

namespace Modelos.Response;

public class TicketResponse
{
    public TicketResponse(Ticket ticket)
    {
        Tipo = ticket.TipoEntrada;
        Fecha = ticket.FechaDeVisita;
        Evento = ConvertirAResponse(ticket.EventoTematico);
    }

    public string Tipo { get; set; }
    public DateTime Fecha { get; set; }
    public EventosTematicosResponse? Evento { get; set; }

    private EventosTematicosResponse? ConvertirAResponse(EventoTematico? evento)
    {
        return evento == null ? null : new EventosTematicosResponse(evento);
    }
}
