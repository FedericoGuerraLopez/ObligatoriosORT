using Microsoft.AspNetCore.Mvc;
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
}
