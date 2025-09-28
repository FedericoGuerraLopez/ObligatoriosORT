using Microsoft.AspNetCore.Mvc;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("api/sesiones")]
public class SesionController : ControllerBase
{
    private readonly ISesionServicio _sesionServicio;
    public SesionController(ISesionServicio sesionServicio) => _sesionServicio = sesionServicio;
}
