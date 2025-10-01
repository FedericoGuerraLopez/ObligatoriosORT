using Microsoft.AspNetCore.Mvc;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

public class TicketController(ITicketServicio ticketServicio) : ControllerBase
{
}
