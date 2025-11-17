using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;

[TestClass]
public class EstrategiaPuntuacionControllerTest
{
    private Atraccion _atraccion = null!;
    private Mock<IAtraccionServicio> _atraccionMock = null!;
    private Mock<IEstrategiaLogic> _estrategiaMock = null!;
    private EstrategiaPuntuacionController _controller = null!;
    private EstrategiaPuntuacion _estrategia = null!;
    private Mock<IPuntuacionServicio> _puntuacionMock = null!;
    private EstrategiaPuntuacionRequest _request = null!;
    private Usuario _usuario = null!;
    private Mock<IUsuarioServicio> _usuarioMock = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _puntuacionMock = new Mock<IPuntuacionServicio>(MockBehavior.Strict);
        _atraccionMock = new Mock<IAtraccionServicio>(MockBehavior.Strict);
        _usuarioMock = new Mock<IUsuarioServicio>(MockBehavior.Strict);
        _estrategiaMock = new Mock<IEstrategiaLogic>(MockBehavior.Strict);

        _controller = new EstrategiaPuntuacionController(
            _puntuacionMock.Object,
            _atraccionMock.Object,
            _usuarioMock.Object,
            _estrategiaMock.Object);

        _estrategia = new PuntuacionPorAtraccion();
        _request = new EstrategiaPuntuacionRequest
        {
            AtraccionId = Guid.NewGuid(),
            UsuarioId = Guid.NewGuid()
        };

        _atraccion = new Atraccion("Test", "Montaña rusa", 12, 0, 50, "Desc");
        _usuario = new Usuario();
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_LlamaCorrectamenteAlServicio_RetornaCorrectamente()
    {
        _puntuacionMock.Setup(s => s.ObtenerEstrategiaActiva()).Returns(_estrategia);

        IActionResult controllerResponde = _controller.ObtenerEstrategiaActiva();
        var resultado = controllerResponde as ObjectResult;

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_RetornaLosDatosCorrectos()
    {
        var id = Guid.NewGuid();
        _estrategia.Id = id;
        _puntuacionMock.Setup(s => s.ObtenerEstrategiaActiva()).Returns(_estrategia);

        IActionResult controllerResponse = _controller.ObtenerEstrategiaActiva();
        var resultado = controllerResponse as OkObjectResult;
        var response = resultado!.Value as EstrategiaPuntuacionResponse;

        Assert.IsNotNull(resultado);
        Assert.IsNotNull(response);
        Assert.AreEqual(id, response.Id);
        Assert.AreEqual("PorAtraccion", response.Nombre);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_ConEstrategiaPorAtraccion_LlamaAlServicioYRetornaNoContent()
    {
        var request = new EstrategiaPuntuacionRequest { TipoEstrategia = "PorAtraccion" };
        _puntuacionMock.Setup(s => s.CambiarEstrategiaActiva(It.IsAny<PuntuacionPorAtraccion>()));

        IActionResult controllerResponde = _controller.CambiarEstrategiaActiva(request);

        Assert.IsInstanceOfType(controllerResponde, typeof(NoContentResult));
        _puntuacionMock.Verify(s => s.CambiarEstrategiaActiva(It.IsAny<PuntuacionPorAtraccion>()), Times.Once);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_ConEstrategiaPorEvento_LlamaAlServicioCorrectamente()
    {
        var request = new EstrategiaPuntuacionRequest
        {
            TipoEstrategia = "PorEvento",
            PuntosBase = 30,
            Multiplicador = 4.0
        };

        _puntuacionMock.Setup(s => s.CambiarEstrategiaActiva(
            It.Is<PuntuacionPorEvento>(e => e.PuntosBase == 30 && Math.Abs(e.Multiplicador - 4.0) < 0.0001)));

        IActionResult controllerResponde = _controller.CambiarEstrategiaActiva(request);

        Assert.IsInstanceOfType(controllerResponde, typeof(NoContentResult));
        _puntuacionMock.Verify(s => s.CambiarEstrategiaActiva(It.IsAny<PuntuacionPorEvento>()), Times.Once);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_ConEstrategiaPorCombo_LlamaAlServicioCorrectamente()
    {
        var atraccion1 = new Atraccion("Montaña", "Montaña rusa", 12, 0, 50, "Desc");
        var atraccion2 = new Atraccion("Simulador", "Simulador", 10, 0, 30, "Desc");

        var req = new EstrategiaPuntuacionRequest
        {
            TipoEstrategia = "PorCombo",
            PuntosBonificacion = 150,
            VentanaMinutos = 20,
            AtraccionesIds = [atraccion1.Id, atraccion2.Id]
        };

        _atraccionMock.Setup(s => s.ObtenerAtraccion(atraccion1.Id)).Returns(atraccion1);
        _atraccionMock.Setup(s => s.ObtenerAtraccion(atraccion2.Id)).Returns(atraccion2);
        _puntuacionMock.Setup(s => s.CambiarEstrategiaActiva(
            It.Is<PuntuacionPorCombo>(e =>
                e.PuntosBonificacion == 150 &&
                e.VentanaMinutos == 20 &&
                e.Atracciones!.Count == 2)));

        IActionResult controllerResponse = _controller.CambiarEstrategiaActiva(req);

        Assert.IsInstanceOfType(controllerResponse, typeof(NoContentResult));
        _puntuacionMock.Verify(s => s.CambiarEstrategiaActiva(It.IsAny<PuntuacionPorCombo>()), Times.Once);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_ConPlugin_UsaLoaderYServicioCorrectamente()
    {
        var plugin = new PuntuacionPorAtraccion();
        var pluginTypeFullName = plugin.GetType().FullName;
        var request = new EstrategiaPuntuacionRequest
        {
            PluginTypeFullName = pluginTypeFullName
        };

        _estrategiaMock.Setup(l => l.GetAllEstrategias())
            .Returns([plugin]);
        _puntuacionMock.Setup(s => s.CambiarEstrategiaActiva(plugin));

        IActionResult controllerResponse = _controller.CambiarEstrategiaActiva(request);

        Assert.IsInstanceOfType(controllerResponse, typeof(NoContentResult));
        _estrategiaMock.Verify(l => l.GetAllEstrategias(), Times.Once);
        _puntuacionMock.Verify(s => s.CambiarEstrategiaActiva(plugin), Times.Once);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_ConPluginInexistente_RetornaBadRequest()
    {
        var req = new EstrategiaPuntuacionRequest
        {
            PluginTypeFullName = "Plugins.AlgoQueNoExiste"
        };

        _estrategiaMock.Setup(l => l.GetAllEstrategias())
            .Returns([]);

        IActionResult controllerResponse = _controller.CambiarEstrategiaActiva(req);

        var resultado = controllerResponse as BadRequestObjectResult;

        Assert.IsNotNull(resultado);
        Assert.IsInstanceOfType(resultado, typeof(BadRequestObjectResult));
        _estrategiaMock.Verify(l => l.GetAllEstrategias(), Times.Once);
        _puntuacionMock.Verify(
            s => s.CambiarEstrategiaActiva(It.IsAny<EstrategiaPuntuacion>()),
            Times.Never);
    }

    [TestMethod]
    public void ListarPlugins_RetornaOkConListaDePlugins()
    {
        var plugin1 = new PuntuacionPorAtraccion();
        var plugin2 = new PuntuacionPorAtraccion();
        var estrategias = new List<EstrategiaPuntuacion> { plugin1, plugin2 };

        _estrategiaMock.Setup(l => l.GetAllEstrategias())
            .Returns(estrategias);

        IActionResult controllerResponse = _controller.ListarPlugins();
        var resultado = controllerResponse as OkObjectResult;
        var lista = resultado!.Value as IEnumerable<object>;

        Assert.IsNotNull(resultado);
        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        Assert.IsNotNull(resultado.Value);
        Assert.IsNotNull(lista);
        Assert.AreEqual(2, lista.Count());
        _estrategiaMock.Verify(l => l.GetAllEstrategias(), Times.Once);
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

        IActionResult controllerResponse = _controller.OtorgarPuntos(_request);
        var resultado = controllerResponse as OkObjectResult;

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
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

        IActionResult controllerResponse = _controller.OtorgarPuntos(_request);
        var resultado = controllerResponse as OkObjectResult;

        Assert.IsNotNull(resultado);
        var response = resultado.Value as EstrategiaPuntuacionResponse;
        Assert.IsNotNull(response);
        Assert.AreEqual(150, response.Puntos);
    }
}
