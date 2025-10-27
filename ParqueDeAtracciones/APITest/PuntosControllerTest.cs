using Dominio;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest.FiltroTest;
[TestClass]
public class PuntosControllerTest
{
    private static Mock<IPuntuacionServicio> _puntuacionMock = null!;
    private PuntosController _controller = null!;
    private List<PuntuacionHistorial> _historial = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _puntuacionMock = new Mock<IPuntuacionServicio>(MockBehavior.Strict);
        _controller = new PuntosController(_puntuacionMock.Object);
        _historial = new List<PuntuacionHistorial> { new PuntuacionHistorial() };
    }

    [TestMethod]
    public void ObtenerHistorial_LlamaCorrectamenteAlServicio_EntoncesRetornaOk()
    {
        var usuarioId = Guid.NewGuid();
        DateTime? desde = new DateTime(2025, 10, 1);
        DateTime? hasta = new DateTime(2025, 10, 31);

        _puntuacionMock.Setup(s => s.ObtenerHistorial(usuarioId, desde, hasta))
            .Returns(_historial);

        IActionResult? resp = _controller.ObtenerHistorial(usuarioId, desde, hasta);

        Assert.IsInstanceOfType(resp, typeof(OkObjectResult));
        _puntuacionMock.Verify(s => s.ObtenerHistorial(usuarioId, desde, hasta), Times.Once);
        _puntuacionMock.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ObtenerSaldo_LlamaCorrectamenteAlServicio_EntoncesRetornaOkConTotal()
    {
        var usuarioId = Guid.NewGuid();
        _puntuacionMock.Setup(s => s.ObtenerSaldo(usuarioId)).Returns(120);

        IActionResult? response = _controller.ObtenerSaldo(usuarioId);

        var ok = response as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.IsInstanceOfType(ok, typeof(OkObjectResult));
        _puntuacionMock.Verify(s => s.ObtenerSaldo(usuarioId), Times.Once);
        _puntuacionMock.VerifyNoOtherCalls();
    }
}
