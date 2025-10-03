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
        var id = servicio.CrearVisita(req.UsuarioId, req.AtraccionId);
        return Created(string.Empty, id);
    }
}
