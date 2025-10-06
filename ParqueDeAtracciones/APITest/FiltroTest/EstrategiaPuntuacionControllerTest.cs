using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest.FiltroTest;

[TestClass]
public class EstrategiaPuntuacionControllerTest
{
    private Mock<IPuntuacionServicio> _puntuacionMock = null!;
    private EstrategiaPuntuacionController _controller = null!;
    private EstrategiaPuntuacion _estrategia = null!;
    private EstrategiaPuntuacionRequest _request = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _puntuacionMock = new Mock<IPuntuacionServicio>(MockBehavior.Strict);
        _controller = new EstrategiaPuntuacionController(_puntuacionMock.Object);
        _estrategia = new PuntuacionPorAtraccion();
        _request = new EstrategiaPuntuacionRequest
        {
            AtraccionId = Guid.NewGuid(),
            UsuarioId = Guid.NewGuid()
        };
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_LlamaCorrectamenteAlServicio_RetornaCorrectamente()
    {
        _puntuacionMock.Setup(s => s.ObtenerEstrategiaActiva()).Returns(_estrategia);

        IActionResult? controllerResponde = _controller.ObtenerEstrategiaActiva();
        var result = controllerResponde as ObjectResult;

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_RetornaLosDatosCorrectos()
    {
        var id = Guid.NewGuid();
        _estrategia.Id = id;
        _puntuacionMock.Setup(s => s.ObtenerEstrategiaActiva()).Returns(_estrategia);

        IActionResult? controllerResponde = _controller.ObtenerEstrategiaActiva();
        var result = controllerResponde as OkObjectResult;

        Assert.IsNotNull(result);
        var response = result.Value as Modelos.Response.EstrategiaPuntuacionResponse;
        Assert.IsNotNull(response);
        Assert.AreEqual(id, response.Id);
        Assert.AreEqual("PorAtraccion", response.Nombre);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_ConEstrategiaPorAtraccion_LlamaAlServicioYRetornaNoContent()
    {
        var req = new EstrategiaPuntuacionRequest
        {
            TipoEstrategia = "PorAtraccion"
        };

        _puntuacionMock.Setup(s => s.CambiarEstrategiaActiva(It.IsAny<PuntuacionPorAtraccion>()));

        IActionResult? controllerResponde = _controller.CambiarEstrategiaActiva(req);

        Assert.IsInstanceOfType(controllerResponde, typeof(NoContentResult));
        _puntuacionMock.Verify(s => s.CambiarEstrategiaActiva(It.IsAny<PuntuacionPorAtraccion>()), Times.Once);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_ConEstrategiaPorEvento_LlamaAlServicioCorrectamente()
    {
        var req = new EstrategiaPuntuacionRequest
        {
            TipoEstrategia = "PorEvento",
            PuntosBase = 30,
            Multiplicador = 4.0
        };

        _puntuacionMock.Setup(s => s.CambiarEstrategiaActiva(
            It.Is<PuntuacionPorEvento>(e => e.PuntosBase == 30 && e.Multiplicador == 4.0)));

        IActionResult? controllerResponde = _controller.CambiarEstrategiaActiva(req);

        Assert.IsInstanceOfType(controllerResponde, typeof(NoContentResult));
        _puntuacionMock.Verify(s => s.CambiarEstrategiaActiva(It.IsAny<PuntuacionPorEvento>()), Times.Once);
    }
}
