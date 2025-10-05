using Microsoft.AspNetCore.Mvc;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;
[ApiController]
[Route("api/[controller]")]

public class ReporteController(IVisitaServicio visitaServicio) : ControllerBase
{
    [HttpGet("uso-atracciones")]
    public IActionResult GetUsoAtracciones([FromQuery] DateTime desde, [FromQuery] DateTime hasta)
    {
        var reporte = visitaServicio.ReporteUsoAtracciones(desde, hasta);
        return Ok(reporte);
    }
}
