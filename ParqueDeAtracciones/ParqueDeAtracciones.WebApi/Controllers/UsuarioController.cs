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
    public IActionResult CrearUsuario([FromBody] UsuarioRequest usuario)
    {
        Guid id = usuarioServicio.CrearUsuario(usuario.ToEntity(), usuario.TicketsIds);
        return Created(string.Empty, id);
    }

    [HttpPut("{idUsuario}")]
    [FiltroAutorizacion(typeof(RolVisitante))]
    public IActionResult ModificarUsuario(Guid idUsuario, [FromBody] UsuarioRequest usuario)
    {
        usuarioServicio.ModificarUsuario(idUsuario, usuario.ToEntity());
        return NoContent();
    }

    [HttpGet("{idUsuario}")]
    [FiltroAutenticacion]
    public IActionResult ObtenerUsuario([FromRoute] Guid idUsuario)
    {
        var usuarioResponse = new UsuarioResponse(usuarioServicio.ObtenerUsuarioPorID(idUsuario));

        return Ok(usuarioResponse);
    }

    [HttpGet]
    [FiltroAutenticacion]
    public IActionResult ObtenerUsuarios()
    {
        List<UsuarioResponse> usuarios = usuarioServicio.ObtenerUsuarios()
            .ConvertAll(usuarioResponse => new UsuarioResponse(usuarioResponse));

        return Ok(usuarios);
    }

    [HttpGet("{idUsuario}/visitas")]
    [FiltroAutenticacion]
    public IActionResult ObtenerVisitasDeUsuario([FromRoute] Guid idUsuario)
    {
        List<VisitaResponse> visitas = visitaServicio.ObtenerVisitasPorUsuario(idUsuario)
            .ConvertAll(visitaResponse => new VisitaResponse(visitaResponse));
        return Ok(visitas);
    }

    [HttpGet("ranking-dia")]
    [FiltroAutorizacion(typeof(RolAdministrador), typeof(RolVisitante))]
    public IActionResult ObtenerTop10VisitantesDelDia()
    {
        List<UsuarioResponse> response = usuarioServicio.ObtenerTop10VisitantesDelDia()
            .ConvertAll(u => new UsuarioResponse(u));
        return Ok(response);
    }

    [HttpPost("public/visitantes")]
    public IActionResult RegistrarVisitante([FromBody] UsuarioRequest req)
    {
        var id = usuarioServicio.RegistrarVisitante(req);
        return Created(string.Empty, id);
    }
}
