using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using ParqueDeAtracciones.WebApi.Filtros;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("visitas")]
public class VisitaController(IVisitaServicio servicio) : ControllerBase
{
    [HttpPost]
    [FiltroAutorizacion(typeof(RolOperadorDeAtracciones))]
    public IActionResult CrearVisita([FromBody] VisitaRequest req)
    {
        Guid id = servicio.CrearVisita(req.UsuarioId, req.AtraccionId);
        return Created(string.Empty, id);
    }

    [HttpGet("{id:guid}")]
    [FiltroAutenticacion]
    public IActionResult ObtenerVisita(Guid id)
    {
        var visita = new VisitaResponse(servicio.ObtenerVisita(id));
        return Ok(visita);
    }

    [HttpPatch("{id:guid}/salida")]
    [FiltroAutorizacion(typeof(RolOperadorDeAtracciones))]
    public IActionResult MarcarSalida([FromRoute] Guid id)
    {
        servicio.MarcarSalida(id);
        return NoContent();
    }
}
