// ParqueDeAtracciones.WebApi/Controllers/SesionController.cs

using Dominio;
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
        Sesion sesion = sesionServicio.Autenticar(req.Correo, req.Contrasena);

        var resp = new LoginResponse
        {
            UsuarioId = sesion.UsuarioId,
            SessionString = sesion.Token,
            RolPrincipal = sesion.RolPrincipal.Nombre
        };

        return Ok(resp);
    }

    [HttpDelete]
    public IActionResult Logout([FromHeader(Name = "Authorization")] Guid sessionId)
    {
        sesionServicio.Logout(sessionId);
        return NoContent();
    }
}
