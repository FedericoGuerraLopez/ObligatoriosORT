using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("api/visitas")]
public class VisitaController(IVisitaServicio servicio) : ControllerBase
{
    [HttpPost]
    public IActionResult CrearVisita([FromBody] VisitaRequest req)
    {
        Guid id = servicio.CrearVisita(req.UsuarioId, req.AtraccionId);
        return Created(string.Empty, id);
    }

    [HttpGet("{id:guid}")]
    public IActionResult ObtenerVisita(Guid id)
    {
        Visita v = servicio.ObtenerVisita(id);
        var resp = new VisitaResponse
        {
            Id = v.Id,
            UsuarioId = v.UsuarioId,
            AtraccionId = v.AtraccionId,
            FechaVisita = v.FechaVisita
        };
        return Ok(resp);
    }
}
