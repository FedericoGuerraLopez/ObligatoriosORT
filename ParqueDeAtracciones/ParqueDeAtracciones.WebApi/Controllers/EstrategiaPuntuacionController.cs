using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

public class EstrategiaPuntuacionController(IPuntuacionServicio puntuacionServicio, IAtraccionServicio atraccionServicio, IUsuarioServicio usuarioServicio) : Controller
{
    [HttpGet("activa")]
    public IActionResult ObtenerEstrategiaActiva()
    {
        EstrategiaPuntuacion estrategia = puntuacionServicio.ObtenerEstrategiaActiva();
        var resp = new EstrategiaPuntuacionResponse { Id = estrategia.Id, Nombre = estrategia.Nombre };
        return Ok(resp);
    }

    [HttpPut("activa")]
    public IActionResult CambiarEstrategiaActiva([FromBody] EstrategiaPuntuacionRequest req)
    {
        if(req.TipoEstrategia == "PorCombo")
        {
            var atracciones = req.AtraccionesIds!
                .Select(id => atraccionServicio.ObtenerAtraccion(id))
                .Where(a => a != null)
                .ToList()!;

            var puntos = req.PuntosBonificacion ?? 120;
            var ventana = req.VentanaMinutos ?? 15;

            var estrategia = new PuntuacionPorCombo(puntos, ventana, atracciones);
            puntuacionServicio.CambiarEstrategiaActiva(estrategia);
        }
        else
        {
            puntuacionServicio.CambiarEstrategiaActiva(req.ToEntity());
        }

        return NoContent();
    }

    [HttpPost("otorgar-puntos")]
    public IActionResult OtorgarPuntos([FromBody] EstrategiaPuntuacionRequest req)
    {
        Atraccion atraccion = atraccionServicio.ObtenerAtraccion(req.AtraccionId!.Value);
        Usuario usuario = usuarioServicio.ObtenerUsuarioPorID(req.UsuarioId!.Value);

        var puntos = puntuacionServicio.OtorgarPuntos(atraccion, usuario);

        var resp = new EstrategiaPuntuacionResponse
        {
            Puntos = puntos
        };

        return Ok(resp);
    }
}
