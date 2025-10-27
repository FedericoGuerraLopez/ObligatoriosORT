using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Response;
using ParqueDeAtracciones.WebApi.Filtros;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;
[ApiController]
[Route("usuarios/{usuarioId:guid}/puntos")]
public class PuntosController : ControllerBase
{
    private readonly IPuntuacionServicio _puntuacionServicio;

    public PuntosController(IPuntuacionServicio puntuacionServicio)
    {
        _puntuacionServicio = puntuacionServicio;
    }

    [HttpGet("historial")]
    [FiltroAutenticacion]
    public IActionResult ObtenerHistorial(Guid usuarioId, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
    {
        List<PuntuacionHistorial> historial = _puntuacionServicio.ObtenerHistorial(usuarioId, desde, hasta);
        List<PuntuacionHistorialResponse> response = historial.Select(x => new PuntuacionHistorialResponse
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
        var total = _puntuacionServicio.ObtenerSaldo(usuarioId);
        return Ok(new SaldoResponse { UsuarioId = usuarioId, Total = total });
    }
}
