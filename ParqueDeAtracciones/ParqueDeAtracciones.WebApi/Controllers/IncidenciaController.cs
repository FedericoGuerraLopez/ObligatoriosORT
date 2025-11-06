using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using ParqueDeAtracciones.WebApi.Filtros;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("incidencias")]
public class IncidenciaController(IIncidenciaServicio incidenciaServicio) : ControllerBase
{
    [HttpPost]
    [FiltroAutorizacion(typeof(RolAdministrador), typeof(RolOperadorDeAtracciones))]
    public IActionResult CrearIncidencia([FromBody] IncidenciaRequest request)
    {
        Guid id = incidenciaServicio.CrearIncidencia(request.ToEntity());
        return Created(string.Empty, id);
    }

    [HttpDelete("{idIncidencia}")]
    [FiltroAutorizacion(typeof(RolAdministrador), typeof(RolOperadorDeAtracciones))]
    public IActionResult EliminarIncidencia([FromRoute] Guid idIncidencia)
    {
        incidenciaServicio.EliminarIncidencia(idIncidencia);
        return NoContent();
    }
}
