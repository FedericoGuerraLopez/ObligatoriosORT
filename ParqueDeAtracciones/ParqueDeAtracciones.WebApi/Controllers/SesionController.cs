using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("api/sesiones")]
public class SesionController(ISesionServicio sesionServicio) : ControllerBase
{
    [HttpPost]
    public IActionResult Login([FromBody] UsuarioLoginRequest req)
    {
        LoginResponse resp = sesionServicio.Autenticar(req.Correo, req.Contrasena);
        return Ok(resp);
    }

    [HttpDelete]
    public IActionResult Logout([FromHeader(Name = "Authorization")] Guid sessionId)
    {
        sesionServicio.Logout(sessionId);
        return NoContent();
    }
}
