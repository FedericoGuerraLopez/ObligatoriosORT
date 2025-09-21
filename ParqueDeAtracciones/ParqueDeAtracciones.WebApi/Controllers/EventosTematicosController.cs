using Microsoft.AspNetCore.Mvc;
using Servicios;

namespace API.Controllers;
[ApiController]

[Route("[controller]")]
public class EventosTematicosController : ControllerBase
{
    private readonly IEventosTematicosServicio _eventosTematicosServicio;

    public EventosTematicosController(IEventosTematicosServicio eventosTematicosServicio)
    {
        _eventosTematicosServicio = eventosTematicosServicio;
    }
}
