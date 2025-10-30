using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Response;
using ParqueDeAtracciones.WebApi.Filtros;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;
[ApiController]
[Route("usuarios/{usuarioId:guid}/puntos")]
public class PuntosController(IPuntuacionServicio puntuacionServicio) : ControllerBase
{
    [HttpGet("historial")]
    [FiltroAutenticacion]
    public IActionResult ObtenerHistorial(Guid usuarioId, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
    {
        var historial = puntuacionServicio.ObtenerHistorial(usuarioId, desde, hasta);
        var response = historial.Select(x => new PuntuacionHistorialResponse
        {
            FechaHora = x.FechaHora,
            Origen = x.Origen,
            Detalle = x.Detalle,
            Puntos = x.Puntos,
            Estrategia = x.EstrategiaNombre
        }).ToList();

        return Ok(response);
    }

    [HttpGet("saldo")]
    [FiltroAutenticacion]
    public IActionResult ObtenerSaldo(Guid usuarioId)
    {
        var total = puntuacionServicio.ObtenerSaldo(usuarioId);
        return Ok(new SaldoResponse { UsuarioId = usuarioId, Total = total });
    }
}
