using System.Globalization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("api/fecha")]
public class FechaHoraController(IFechaHoraServicio fechaHoraServicio) : ControllerBase
{
    public IFechaHoraServicio FechaHoraServicio { get; } = fechaHoraServicio;

    [HttpGet]
    public IActionResult ObtenerFechaHoraActual()
    {
        var now = FechaHoraServicio.ObtenerAhora();
        var dto = new FechaHoraResponse
        {
            // Pasamos DateTime a string con formato ISO local (sin segundos)
            FechaHora = now.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture),
            EsConfigurada = FechaHoraServicio.LaHoraEsConfigurada()
        };
        return Ok(dto);
    }

    [HttpPost]
    public IActionResult ConfigurarFechaHora([FromBody] FechaHoraRequest req)
    {
        var dt = DateTime.ParseExact(
            req.Fecha,
            "yyyy-MM-ddTHH:mm",
            CultureInfo.InvariantCulture
        );

        FechaHoraServicio.ConfigurarFechaHora(dt.ToString());
        return NoContent();
    }
}
