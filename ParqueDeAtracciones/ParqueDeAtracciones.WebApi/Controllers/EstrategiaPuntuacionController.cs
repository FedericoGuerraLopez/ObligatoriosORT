using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

public class EstrategiaPuntuacionController(IPuntuacionServicio servicio) : Controller
{
    [HttpGet("activa")]
    public IActionResult ObtenerEstrategiaActiva()
    {
        EstrategiaPuntuacion estrategia = servicio.ObtenerEstrategiaActiva();
        var resp = new EstrategiaPuntuacionResponse
        {
            Id = estrategia.Id,
            Nombre = estrategia.Nombre
        };
        return Ok(resp);
    }

    [HttpPut("activa")]
    public IActionResult CambiarEstrategiaActiva([FromBody] EstrategiaPuntuacionRequest req)
    {
        servicio.CambiarEstrategiaActiva(req.ToEntity());
        return NoContent();
    }
}
