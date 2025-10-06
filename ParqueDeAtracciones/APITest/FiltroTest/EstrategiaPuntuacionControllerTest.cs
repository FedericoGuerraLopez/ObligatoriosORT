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
    private Mock<IAtraccionServicio> _atraccionMock = null!;
    private Mock<IUsuarioServicio> _usuarioMock = null!;
    private Atraccion _atraccion = null!;
    private Usuario _usuario = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _puntuacionMock = new Mock<IPuntuacionServicio>(MockBehavior.Strict);
        _atraccionMock = new Mock<IAtraccionServicio>(MockBehavior.Strict);
        _usuarioMock = new Mock<IUsuarioServicio>(MockBehavior.Strict);
        _controller = new EstrategiaPuntuacionController(_puntuacionMock.Object, _atraccionMock.Object, _usuarioMock.Object);
        _estrategia = new PuntuacionPorAtraccion();
        _request = new EstrategiaPuntuacionRequest
        {
            AtraccionId = Guid.NewGuid(),
            UsuarioId = Guid.NewGuid()
        };

        _atraccion = new Atraccion("Test", "Montaña Rusa", 12, 0, 50, "Desc", 0);
        _usuario = new Usuario();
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

    [TestMethod]
    public void CambiarEstrategiaActiva_ConEstrategiaPorCombo_LlamaAlServicioCorrectamente()
    {
        var atraccion1 = new Atraccion("Montaña", "Montaña Rusa", 12, 0, 50, "Desc", 0);
        var atraccion2 = new Atraccion("Simulador", "Simulador", 10, 0, 30, "Desc", 0);

        var req = new EstrategiaPuntuacionRequest
        {
            TipoEstrategia = "PorCombo",
            PuntosBonificacion = 150,
            VentanaMinutos = 20,
            AtraccionesIds = new List<Guid> { atraccion1.Id, atraccion2.Id }
        };

        _atraccionMock.Setup(s => s.ObtenerAtraccion(atraccion1.Id)).Returns(atraccion1);
        _atraccionMock.Setup(s => s.ObtenerAtraccion(atraccion2.Id)).Returns(atraccion2);
        _puntuacionMock.Setup(s => s.CambiarEstrategiaActiva(
            It.Is<PuntuacionPorCombo>(e =>
                e.PuntosBonificacion == 150 &&
                e.VentanaMinutos == 20 &&
                e.Atracciones!.Count == 2)));

        IActionResult? controllerResponde = _controller.CambiarEstrategiaActiva(req);

        Assert.IsInstanceOfType(controllerResponde, typeof(NoContentResult));
        _puntuacionMock.Verify(s => s.CambiarEstrategiaActiva(It.IsAny<PuntuacionPorCombo>()), Times.Once);
    }

    [TestMethod]
    public void OtorgarPuntos_LlamaCorrectamenteAlServicio_RetornaOkConPuntos()
    {
        _atraccionMock.Setup(s => s.ObtenerAtraccion(_request.AtraccionId!.Value))
            .Returns(_atraccion);
        _usuarioMock.Setup(s => s.ObtenerUsuarioPorID(_request.UsuarioId!.Value))
            .Returns(_usuario);
        _puntuacionMock.Setup(s => s.OtorgarPuntos(_atraccion, _usuario))
            .Returns(100);

        IActionResult? controllerResponde = _controller.OtorgarPuntos(_request);
        var result = controllerResponde as OkObjectResult;

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        _atraccionMock.Verify(s => s.ObtenerAtraccion(_request.AtraccionId!.Value), Times.Once);
        _usuarioMock.Verify(s => s.ObtenerUsuarioPorID(_request.UsuarioId!.Value), Times.Once);
        _puntuacionMock.Verify(s => s.OtorgarPuntos(_atraccion, _usuario), Times.Once);
    }

    [TestMethod]
    public void OtorgarPuntos_RetornaLosDatosCorrectos()
    {
        _atraccionMock.Setup(s => s.ObtenerAtraccion(_request.AtraccionId!.Value))
            .Returns(_atraccion);
        _usuarioMock.Setup(s => s.ObtenerUsuarioPorID(_request.UsuarioId!.Value))
            .Returns(_usuario);
        _puntuacionMock.Setup(s => s.OtorgarPuntos(_atraccion, _usuario))
            .Returns(150);

        IActionResult? controllerResponde = _controller.OtorgarPuntos(_request);
        var result = controllerResponde as OkObjectResult;

        Assert.IsNotNull(result);
        var response = result.Value as Modelos.Response.EstrategiaPuntuacionResponse;
        Assert.IsNotNull(response);
        Assert.AreEqual(150, response.Puntos);
    }
}
