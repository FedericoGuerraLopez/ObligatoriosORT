using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ControllerAtraccion(IAtraccionServicio atraccionServicio) : ControllerBase
{
    [HttpPost]
    public IActionResult AgregarAtraccion(AtraccionRequest atraccion)
    {
        Guid id = atraccionServicio.AgregarAtraccion(atraccion.ToEntity());
        return Created(string.Empty, id);
    }

    [HttpDelete("{idAtraccion}")]
    public IActionResult EliminarAtraccion([FromRoute] Guid idAtraccion)
    {
        atraccionServicio.EliminarAtraccion(idAtraccion);
        return NoContent();
    }

    [HttpGet("{idAtraccion}")]
    public IActionResult ObtenerAtraccion(Guid idAtraccion)
    {
        var response = new AtraccionResponse(atraccionServicio.ObtenerAtraccion(idAtraccion));
        return Ok(response);
    }

    [HttpGet]
    public IActionResult ObtenerAtracciones()
    {
        List<AtraccionResponse> response = atraccionServicio.ObtenerAtracciones()
            .ConvertAll(atraccion => new AtraccionResponse(atraccion));
        return Ok(response);
    }

    [HttpPut("{idAtraccion}")]
    public IActionResult ActualizarAtraccion(Guid idAtraccion, [FromBody] AtraccionRequest atraccion)
    {
        atraccionServicio.ModificarAtraccion(idAtraccion, atraccion.ToEntity());
        return NoContent();
    }

    [HttpGet("{idAtraccion:guid}/aforo-actual")]
    public IActionResult ObtenerAforoActual([FromRoute] Guid idAtraccion)
    {
        var aforo = atraccionServicio.ObtenerAforoActual(idAtraccion);
        return Ok(aforo);
    }

    [HttpGet("{idAtraccion:guid}/capacidadRestante-actual")]
    public IActionResult ObtenerCapacidadRestanteActual([FromRoute] Guid idAtraccion)
    {
        var capacidadRestante = atraccionServicio.ObtenerCapacidadRestanteActual(idAtraccion);
        return Ok(capacidadRestante);
    }

    [HttpGet("{idAtraccion:guid}/cant-incidencias")]
    public IActionResult ObtenerCantIncidencias([FromRoute] Guid idAtraccion)
    {
        var cantIncidencias = atraccionServicio.ObtenerCantidadDeIncidencias(idAtraccion);
        return Ok(cantIncidencias);
    }

    [HttpPut("{idAtraccion:guid}/agregar-incidencias")]
    public IActionResult AgregarIncidenciaPorID([FromRoute] Guid idAtraccion)
    {
        atraccionServicio.AgregarIncidenciaPorID(idAtraccion);
        return NoContent();
    }

    [HttpPut("{idAtraccion:guid}/eliminar-incidencias")]
    public IActionResult EliminarIncidenciaPorID([FromRoute] Guid idAtraccion)
    {
        atraccionServicio.EliminarIncidenciaPorID(idAtraccion);
        return NoContent();
    }

    [HttpPut("{idAtraccion:guid}/modificar-incidencia")]
    public IActionResult ModificarAforoAtraccionPorID([FromRoute] Guid idAtraccion,
        [FromBody] AtraccionRequest atraccion)
    {
        atraccionServicio.ModificarAforoActual(idAtraccion, atraccion.ToEntity());
        return NoContent();
    }
}
