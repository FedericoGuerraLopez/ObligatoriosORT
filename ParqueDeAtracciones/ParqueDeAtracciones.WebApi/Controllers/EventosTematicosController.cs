using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using ParqueDeAtracciones.WebApi.Filtros;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("EventosTematicos")]
public class EventosTematicosController(IEventosTematicosServicio eventosTematicosServicio) : ControllerBase
{
    [HttpPost]
    [FiltroAutorizacion(typeof(RolAdministrador))]
    public IActionResult AgregarEventoTematico(EventosTematicosRequest evento)
    {
        Guid id = eventosTematicosServicio.AgregarEventoTematico(evento.ToEntity(), evento.AtraccionesIds);
        return Created(string.Empty, id);
    }

    [HttpDelete("{idEvento}")]
    [FiltroAutorizacion(typeof(RolAdministrador))]
    public IActionResult EliminarEventoTematico([FromRoute] Guid idEvento)
    {
        eventosTematicosServicio.EliminarEventoTematico(idEvento);
        return NoContent();
    }

    [HttpGet("{idEvento}")]
    [FiltroAutenticacion]
    public IActionResult ObtenerEventoTematico(Guid idEvento)
    {
        var response = new EventosTematicosResponse(eventosTematicosServicio.ObtenerEventoTematico(idEvento));
        return Ok(response);
    }

    [HttpGet]
    [FiltroAutenticacion]
    public IActionResult ObtenerTodosLosEventosTematicos()
    {
        List<EventosTematicosResponse> response = eventosTematicosServicio.ObtenerTodosLosEventosTematicos()
            .ConvertAll(eventoResponse => new EventosTematicosResponse(eventoResponse));
        return Ok(response);
    }
}
