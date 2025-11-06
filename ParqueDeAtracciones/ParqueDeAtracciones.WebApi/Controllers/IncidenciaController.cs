using Microsoft.AspNetCore.Mvc;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Controllers;

[ApiController]
[Route("incidencias")]
public class IncidenciaController(IIncidenciaServicio incidenciaServicio) : ControllerBase
{
}
