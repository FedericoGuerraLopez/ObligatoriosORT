using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Servicios;

namespace ParqueDeAtracciones.WebApi.Controllers;
[ApiController]

[Route("[controller]")]
public class ControllerAtraccion : ControllerBase
{
    private readonly IAtraccionServicio _atraccionServicio;

    public ControllerAtraccion(IAtraccionServicio atraccion)
    {
        _atraccionServicio = atraccion;
    }

    [HttpPost]
    public IActionResult AgregarAtraccion(AtraccionRequest atraccion)
    {
        Guid id = _atraccionServicio.AgregarAtraccion(atraccion.ToEntity());
        return Created(string.Empty, id);
    }

    [HttpDelete("{idAtraccion}")]
    public IActionResult EliminarAtraccion([FromRoute]Guid idAtraccion)
    {
        _atraccionServicio.EliminarAtraccion(idAtraccion);
        return NoContent();
    }

    [HttpGet("{idAtraccion}")]
    public IActionResult ObtenerAtraccion(Guid idAtraccion)
    {
        AtraccionResponse response = new AtraccionResponse(_atraccionServicio.ObtenerAtraccion(idAtraccion));
        return Ok(response);
    }

    [HttpGet]
    public IActionResult ObtenerAtracciones()
    {
        List<AtraccionResponse> response = _atraccionServicio.ObtenerAtracciones().ConvertAll(atraccion => new AtraccionResponse(atraccion));
        return Ok(response);
    }

    [HttpPut("{idAtraccion}")]
    public IActionResult ActualizarAtraccion(Guid idAtraccion, [FromBody] AtraccionRequest atraccion)
    {
        _atraccionServicio.ModificarAtraccion(idAtraccion, atraccion.ToEntity());
        return NoContent();
    }

    [HttpGet("{idAtraccion:guid}/aforo-actual")]
    public IActionResult ObtenerAforoActual([FromRoute] Guid idAtraccion)
    {
        var aforo = _atraccionServicio.ObtenerAforoActual(idAtraccion);
        return Ok(aforo);
    }

    [HttpGet("{idAtraccion:guid}/capacidadRestante-actual")]

    public IActionResult ObtenerCapacidadRestanteActual([FromRoute] Guid idAtraccion)
    {
        var capacidadRestante = _atraccionServicio.ObtenerCapacidadRestanteActual(idAtraccion);
        return Ok(capacidadRestante);
    }

    [HttpGet("{idAtraccion:guid}/cant-incidencias")]
    public IActionResult ObtenerCantIncidencias([FromRoute] Guid idAtraccion)
    {
        var cantIncidencias = _atraccionServicio.ObtenerCantidadDeIncidencias(idAtraccion);
        return Ok(cantIncidencias);
    }

    [HttpPut("{idAtraccion:guid}/agregar-incidencias")]
    public IActionResult AgregarIncidenciaPorID([FromRoute] Guid idAtraccion)
    {
        _atraccionServicio.AgregarIncidenciaPorID(idAtraccion);
        return NoContent();
    }

    [HttpPut("{idAtraccion:guid}/eliminar-incidencias")]
    public IActionResult EliminarIncidenciaPorID([FromRoute] Guid idAtraccion)
    {
        _atraccionServicio.EliminarIncidenciaPorID(idAtraccion);
        return NoContent();
    }

    [HttpPut("{idAtraccion:guid}/modificar-incidencia")]
    public IActionResult ModificarAforoAtraccionPorID([FromRoute] Guid idAtraccion, [FromBody] AtraccionRequest atraccion)
    {
        _atraccionServicio.ModificarAforoActual(idAtraccion, atraccion.ToEntity());
        return NoContent();
    }
}
