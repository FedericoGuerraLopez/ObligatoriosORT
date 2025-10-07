using System.Text.Json.Serialization;
using Dominio;

namespace Modelos.Request;

public class TicketRequest(string tipo, DateTime fechaVisita, Guid? eventoTematicoId)
{
    public string Tipo { get; set; } = tipo;
    public DateTime FechaVisita { get; set; } = fechaVisita;
    public Guid? EventoTematicoId { get; set; } = eventoTematicoId;

    public Ticket ToEntity()
    {
        // si el dominio lo permite, pasá el id de evento
        return new Ticket(Tipo, FechaVisita, null);
    }
}
