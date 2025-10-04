using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("usuarios")]
public class UsuarioController(IUsuarioServicio userServicio, IVisitaServicio visitServicio)
    : ControllerBase
{
    private readonly IVisitaServicio visitaServicio = visitServicio;

    [HttpPost]
    public IActionResult CrearUsuario([FromBody] UsuarioRequest usuario)
    {
        Guid id = userServicio.CrearUsuario(usuario.ToEntity());
        return Created(string.Empty, id);
    }

    [HttpDelete("{idUsuario}")]
    public IActionResult EliminarUsuario([FromRoute] Guid idUsuario)
    {
        userServicio.EliminarUsuario(idUsuario);
        return NoContent();
    }

    [HttpPut("{idUsuario}")]
    public IActionResult ModificarUsuario(Guid idUsuario, [FromBody] UsuarioRequest usuario)
    {
        userServicio.ModificarUsuario(idUsuario, usuario.ToEntity());
        return NoContent();
    }

    [HttpGet("{idUsuario}")]
    public IActionResult ObtenerUsuario([FromRoute] Guid idUsuario)
    {
        var usuarioResponse = new UsuarioResponse(userServicio.ObtenerUsuarioPorID(idUsuario));

        return Ok(usuarioResponse);
    }

    [HttpGet]
    public IActionResult ObtenerUsuarios()
    {
        List<UsuarioResponse> usuarios = userServicio.ObtenerUsuarios()
            .ConvertAll(usuarioResponse => new UsuarioResponse(usuarioResponse));

        return Ok(usuarios);
    }
}
