using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using ParqueDeAtracciones.WebApi.Filtros;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EstrategiaPuntuacionController(
    IPuntuacionServicio puntuacionServicio,
    IAtraccionServicio atraccionServicio,
    IUsuarioServicio usuarioServicio,
    IEstrategiaLogic loader
    ) : Controller
{
    [HttpGet("activa")]
    [FiltroAutenticacion]
    public IActionResult ObtenerEstrategiaActiva()
    {
        EstrategiaPuntuacion estrategia = puntuacionServicio.ObtenerEstrategiaActiva();
        var resp = new EstrategiaPuntuacionResponse { Id = estrategia.Id, Nombre = estrategia.Nombre };
        return Ok(resp);
    }

    [HttpPut("activa")]
    [FiltroAutorizacion(typeof(RolAdministrador))]
    public IActionResult CambiarEstrategiaActiva([FromBody] EstrategiaPuntuacionRequest req)
    {
        // 1) Estrategia PorCombo (interna, con configuración especial)
        if (req.TipoEstrategia == "PorCombo")
        {
            var atracciones = req.AtraccionesIds!
                .Select(atraccionServicio.ObtenerAtraccion)
                .Where(a => a != null)
                .ToList()!;

            var puntos = req.PuntosBonificacion ?? 120;
            var ventana = req.VentanaMinutos ?? 15;

            var estrategia = new PuntuacionPorCombo(puntos, ventana, atracciones);
            puntuacionServicio.CambiarEstrategiaActiva(estrategia);
        }
        else if (!string.IsNullOrEmpty(req.PluginTypeFullName))
        {
            var estrategias = loader.GetAllEstrategias();

            var estrategiaPlugin = estrategias
                .FirstOrDefault(e => e.GetType().FullName == req.PluginTypeFullName);

            if (estrategiaPlugin == null)
            {
                return BadRequest($"No se encontró el plugin {req.PluginTypeFullName}");
            }

            puntuacionServicio.CambiarEstrategiaActiva(estrategiaPlugin);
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
        var puntos = puntuacionServicio.OtorgarPuntos(
            atraccionServicio.ObtenerAtraccion(req.AtraccionId!.Value),
            usuarioServicio.ObtenerUsuarioPorID(req.UsuarioId!.Value));

        var resp = new EstrategiaPuntuacionResponse { Puntos = puntos };

        return Ok(resp);
    }

    [HttpGet("plugins")]
    public IActionResult ListarPlugins()
    {
        var estrategias = loader.GetAllEstrategias()
            .Select(e => new
            {
                e.Nombre,
                TypeFullName = e.GetType().FullName
            })
            .ToList();

        return Ok(estrategias);
    }
}
