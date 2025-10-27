using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using ParqueDeAtracciones.WebApi.Filtros;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("recompensas")]
public class RecompensaController(IRecompensaServicio recompensaServicio) : ControllerBase
{
    private readonly IRecompensaServicio _recompensaServicio = recompensaServicio;

    [HttpPost]
    [FiltroAutorizacion(typeof(RolAdministrador))]
    public IActionResult AgregarRecompensa([FromBody] RecompensaRequest req)
    {
        Guid id = _recompensaServicio.CrearRecompensa(req.ToEntity());
        return Created(string.Empty, value: null);
    }

    [HttpPost("{idRecompensa:guid}/canjes")]
    [FiltroAutenticacion]
    public IActionResult CanjearRecompensa(Guid idRecompensa, [FromBody] CanjeRequest req)
    {
        Guid canjeId = _recompensaServicio.CanjearRecompensa(req.UsuarioId, idRecompensa);
        return Created(string.Empty, value: null);
    }
}
