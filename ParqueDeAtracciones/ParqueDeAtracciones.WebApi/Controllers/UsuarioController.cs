using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using ParqueDeAtracciones.WebApi.Filtros;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("usuarios")]
public class UsuarioController(IUsuarioServicio usuarioServicio, IVisitaServicio visitaServicio) : ControllerBase
{
    [HttpPost]
    [FiltroAutorizacion(typeof(RolAdministrador), typeof(RolVisitante))]
    public IActionResult CrearUsuario([FromBody] UsuarioRequest usuario)
    {
        Guid id = usuarioServicio.CrearUsuario(usuario.ToEntity(), usuario.TicketsIds);
        return Created(string.Empty, id);
    }

    [HttpDelete("{idUsuario}")]
    public IActionResult EliminarUsuario([FromRoute] Guid idUsuario)
    {
        usuarioServicio.EliminarUsuario(idUsuario);
        return NoContent();
    }

    [HttpPut("{idUsuario}")]
    [FiltroAutorizacion(typeof(RolVisitante))]
    public IActionResult ModificarUsuario(Guid idUsuario, [FromBody] UsuarioRequest usuario)
    {
        usuarioServicio.ModificarUsuario(idUsuario, usuario.ToEntity());
        return NoContent();
    }

    [HttpGet("{idUsuario}")]
    public IActionResult ObtenerUsuario([FromRoute] Guid idUsuario)
    {
        var usuarioResponse = new UsuarioResponse(usuarioServicio.ObtenerUsuarioPorID(idUsuario));

        return Ok(usuarioResponse);
    }

    [HttpGet]
    public IActionResult ObtenerUsuarios()
    {
        List<UsuarioResponse> usuarios = usuarioServicio.ObtenerUsuarios()
            .ConvertAll(usuarioResponse => new UsuarioResponse(usuarioResponse));

        return Ok(usuarios);
    }

    [HttpGet("{idUsuario}/visitas")]
    public IActionResult ObtenerVisitasDeUsuario([FromRoute] Guid idUsuario)
    {
        List<VisitaResponse> visitas = visitaServicio.ObtenerVisitasPorUsuario(idUsuario).ConvertAll(visitaResponse => new VisitaResponse(visitaResponse));
        return Ok(visitas);
    }

    [HttpGet("ranking-dia")]
    [FiltroAutorizacion(typeof(RolAdministrador), typeof(RolVisitante))]
    public IActionResult ObtenerTop10VisitantesDelDia()
    {
        List<Usuario> visitantes = usuarioServicio.ObtenerTop10VisitantesDelDia();
        List<UsuarioResponse> response = visitantes.ConvertAll(u => new UsuarioResponse(u));
        return Ok(response);
    }
}
