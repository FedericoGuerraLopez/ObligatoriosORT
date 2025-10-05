using Microsoft.AspNetCore.Mvc;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;
[ApiController]
[Route("api/[controller]")]

public class ReporteController : ControllerBase
{
    private readonly IVisitaServicio _visitaServicio;

    public ReporteController(IVisitaServicio visitaServicio)
    {
        _visitaServicio = visitaServicio;
    }

    [HttpGet("uso-atracciones")]
    public IActionResult GetUsoAtracciones([FromQuery] DateTime desde, [FromQuery] DateTime hasta)
    {
        var reporte = _visitaServicio.ReporteUsoAtracciones(desde, hasta);
        return Ok(reporte);
    }
}
