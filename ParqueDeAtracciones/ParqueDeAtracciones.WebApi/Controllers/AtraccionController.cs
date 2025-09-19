using System;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Servicios;

namespace API.Controllers;
[ApiController]

[Route("[controller]")]
public class ControllerAtraccion : ControllerBase
{
    private readonly IAtraccionServicio _atraccionServicio;

    public ControllerAtraccion(IAtraccionServicio atraccion)
    {
        _atraccionServicio = atraccion;
    }

    [HttpPost]
    public IActionResult AgregarAtraccion(AtraccionRequest atraccion)
    {
        Guid id = _atraccionServicio.AgregarAtraccion(atraccion);
        return Created(string.Empty,id);
    }
}
