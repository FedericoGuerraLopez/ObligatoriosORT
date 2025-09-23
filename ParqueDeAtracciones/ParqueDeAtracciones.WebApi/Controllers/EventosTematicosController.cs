using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;
[ApiController]

[Route("[controller]")]
public class EventosTematicosController : ControllerBase
{
    private readonly IEventosTematicosServicio _eventosTematicosServicio;

    public EventosTematicosController(IEventosTematicosServicio eventosTematicosServicio)
    {
        _eventosTematicosServicio = eventosTematicosServicio;
    }

    [HttpPost]
    public IActionResult AgregarEventoTematico(EventosTematicosRequest atraccion)
    {
        Guid id = _eventosTematicosServicio.AgregarEventoTematico(atraccion.ToEntity());
        return Created(string.Empty, id);
    }

    [HttpDelete("{idEvento}")]

    public IActionResult EliminarEventoTematico([FromRoute] Guid idEvento)
    {
        _eventosTematicosServicio.EliminarEventoTematico(idEvento);
        return NoContent();
    }

    [HttpGet("{idEvento}")]
    public IActionResult ObtenerEventoTematico(Guid idEvento)
    {
        EventosTematicosResponse response = new EventosTematicosResponse(_eventosTematicosServicio.ObtenerEventoTematico(idEvento));
        return Ok(response);
    }

    [HttpGet]
    public IActionResult ObtenerTodosLosEventosTematicos()
    {
        List<EventoTematico> response = _eventosTematicosServicio.ObtenerTodosLosEventosTematicos();
        return Ok(response);
    }
}
