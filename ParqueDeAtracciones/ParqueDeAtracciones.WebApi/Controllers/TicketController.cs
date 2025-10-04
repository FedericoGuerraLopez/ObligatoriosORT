using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("tickets")]
public class TicketController(ITicketServicio ticketServicio) : ControllerBase
{
    [HttpPost]
    public IActionResult CrearTicket([FromBody] TicketRequest ticket)
    {
        Guid qr = ticketServicio.CrearTicket(ticket.ToEntity());
        return Created(string.Empty, qr);
    }

    [HttpDelete("{qrTicket}")]
    public IActionResult EliminarTicket([FromRoute] Guid qrTicket)
    {
        ticketServicio.EliminarTicket(qrTicket);
        return NoContent();
    }

    [HttpPut("{qrTicket}")]
    public IActionResult ModificarTicket(Guid qrTicket, [FromBody] TicketRequest ticket)
    {
        ticketServicio.ModificarTicket(qrTicket, ticket.ToEntity());
        return NoContent();
    }

    [HttpGet("{qrTicket}")]
    public IActionResult ObtenerTicket([FromRoute] Guid qrTicket)
    {
        var ticketResponse = new TicketResponse(ticketServicio.ObtenerTicketPorQr(qrTicket));

        return Ok(ticketResponse);
    }

    [HttpGet]
    public IActionResult ObtenerTickets()
    {
        List<TicketResponse> tickets = ticketServicio.ObtenerTickets()
            .ConvertAll(ticketResponse => new TicketResponse(ticketResponse));

        return Ok(tickets);
    }
}
