using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Servicios;

namespace API.Controllers;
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
        Guid id = _eventosTematicosServicio.AgregarEventoTematico(atraccion);
        return Created(string.Empty,id);
    }

    [HttpDelete("{idEvento}")]

    public IActionResult EliminarEventoTematico([FromRoute] Guid idEvento)
    {
        _eventosTematicosServicio.EliminarEventoTematico(idEvento);
        return NoContent();
    }
}
