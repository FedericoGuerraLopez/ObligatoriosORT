using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class EventosTematicosController(IEventosTematicosServicio eventosTematicosServicio) : ControllerBase
{
    [HttpPost]
    public IActionResult AgregarEventoTematico(EventosTematicosRequest evento)
    {
        Guid id = eventosTematicosServicio.AgregarEventoTematico(evento.ToEntity(), evento.AtraccionesIds);
        return Created(string.Empty, id);
    }

    [HttpDelete("{idEvento}")]
    public IActionResult EliminarEventoTematico([FromRoute] Guid idEvento)
    {
        eventosTematicosServicio.EliminarEventoTematico(idEvento);
        return NoContent();
    }

    [HttpGet("{idEvento}")]
    public IActionResult ObtenerEventoTematico(Guid idEvento)
    {
        var response = new EventosTematicosResponse(eventosTematicosServicio.ObtenerEventoTematico(idEvento));
        return Ok(response);
    }

    [HttpGet]
    public IActionResult ObtenerTodosLosEventosTematicos()
    {
        List<EventoTematico>? response = eventosTematicosServicio.ObtenerTodosLosEventosTematicos();
        return Ok(response);
    }
}
