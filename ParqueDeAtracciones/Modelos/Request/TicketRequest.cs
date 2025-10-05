using Dominio;

namespace Modelos.Request;

public class TicketRequest(string tipo, DateTime fechaVisita, Guid? idEvento)
{
    public string Tipo { get; set; } = tipo;
    public DateTime FechaVisita { get; set; } = fechaVisita;
    public Guid? EventoTematicoId { get; set; } = idEvento;

    public Ticket ToEntity()
    {
        return new Ticket(Tipo, FechaVisita, null);
    }
}
