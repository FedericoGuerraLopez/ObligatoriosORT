using Dominio;
using Microsoft.AspNetCore.Mvc;
using ParqueDeAtracciones.WebApi.Filtros;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("Reportes")]
public class ReporteController(IVisitaServicio visitaServicio) : ControllerBase
{
    [HttpGet("uso-atracciones")]
    [FiltroAutorizacion(typeof(RolAdministrador))]
    public IActionResult GetUsoAtracciones([FromQuery] DateTime desde, [FromQuery] DateTime hasta)
    {
        List<Reporte>? reporte = visitaServicio.ReporteUsoAtracciones(desde, hasta);
        return Ok(reporte);
    }
}
