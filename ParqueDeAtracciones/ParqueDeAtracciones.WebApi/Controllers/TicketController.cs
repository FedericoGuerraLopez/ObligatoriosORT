using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

public class TicketController(ITicketServicio ticketServicio) : ControllerBase
{
    [HttpPost]
    public IActionResult CrearTicket([FromBody] TicketRequest ticket)
    {
        Guid qr = ticketServicio.CrearTicket(ticket.ToEntity());
        return Created(string.Empty, qr);
    }
}
