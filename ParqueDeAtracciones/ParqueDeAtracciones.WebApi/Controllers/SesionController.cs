using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("api/sesiones")]
public class SesionController : ControllerBase
{
    private readonly ISesionServicio _sesionServicio;
    public SesionController(ISesionServicio sesionServicio) => _sesionServicio = sesionServicio;

    [HttpPost]
    public IActionResult Login([FromBody] UsuarioLoginRequest req)
    {
        LoginResponse resp = _sesionServicio.Autenticar(req.Correo, req.Contrasena);
        return Ok(resp);
    }

    [HttpDelete]
    public IActionResult Logout([FromHeader(Name = "Authorization")] Guid sessionId)
    {
        _sesionServicio.Logout(sessionId);
        return NoContent();
    }
}
