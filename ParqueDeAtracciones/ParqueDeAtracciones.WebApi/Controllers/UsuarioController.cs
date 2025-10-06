using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("usuarios")]
public class UsuarioController(IUsuarioServicio usuarioServicio, IVisitaServicio visitaServicio) : ControllerBase
{
    [HttpPost]
    public IActionResult CrearUsuario([FromBody] UsuarioRequest usuario)
    {
        Usuario usuarioEntity = usuario.ToEntity();
        Guid id = usuarioServicio.CrearUsuario(usuarioEntity, usuario.TicketsIds);
        return Created(string.Empty, id);
    }

    [HttpDelete("{idUsuario}")]
    public IActionResult EliminarUsuario([FromRoute] Guid idUsuario)
    {
        usuarioServicio.EliminarUsuario(idUsuario);
        return NoContent();
    }

    [HttpPut("{idUsuario}")]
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
        List<Visita> visitas = visitaServicio.ObtenerVisitasPorUsuario(idUsuario);

        List<VisitaResponse> resp = visitas.ConvertAll(v => new VisitaResponse
        {
            Id = v.Id,
            UsuarioId = v.UsuarioId,
            AtraccionId = v.AtraccionId,
            FechaVisita = v.FechaVisita
        });

        return Ok(resp);
    }
}
