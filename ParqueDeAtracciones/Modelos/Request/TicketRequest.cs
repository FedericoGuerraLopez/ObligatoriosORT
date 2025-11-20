using Dominio;

namespace Modelos.Request;

public class TicketRequest
{
    public string Tipo { get; set; } = string.Empty;
    public DateTime FechaVisita { get; set; }
    public Guid? EventoTematicoId { get; set; }

    public TicketRequest()
    {
    }

    public TicketRequest(string tipo, DateTime fechaVisita, Guid? eventoTematicoId)
    {
        Tipo = tipo;
        FechaVisita = fechaVisita;
        EventoTematicoId = eventoTematicoId;
    }

    public Ticket ToEntity()
    {
        return new Ticket(Tipo, FechaVisita, null);
    }
}
