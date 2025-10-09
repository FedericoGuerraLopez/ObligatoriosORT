using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using ParqueDeAtracciones.WebApi.Filtros;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("tickets")]
public class TicketController(ITicketServicio ticketServicio) : ControllerBase
{
    [HttpPost]
    [FiltroAutorizacion(typeof(RolVisitante))]
    public IActionResult CrearTicket(
        [FromBody] TicketRequest ticket,
        [FromHeader(Name = "Authorization")] Guid token)
    {
        Guid qr = ticketServicio.CrearTicketParaUsuarioAutenticado(ticket.ToEntity(), ticket.EventoTematicoId, token);
        return Created(string.Empty, qr);
    }

    [HttpGet("{qrTicket}")]
    [FiltroAutenticacion]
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
