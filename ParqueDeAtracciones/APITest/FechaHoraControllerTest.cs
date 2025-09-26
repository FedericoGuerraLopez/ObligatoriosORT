using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;
[TestClass]
public class FechaHoraControllerTest
{
    private static Mock<IFechaHoraServicio> _fechaMock = new Mock<IFechaHoraServicio>(MockBehavior.Strict);
    private FechaHoraController _controllerFecha = new FechaHoraController(_fechaMock.Object);
    private FechaHoraRequest _request = null!;
    private FechaHoraResponse _response = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _fechaMock = new Mock<IFechaHoraServicio>(MockBehavior.Strict);
        _controllerFecha = new FechaHoraController(_fechaMock.Object);
        _request = new FechaHoraRequest { Fecha = "2025-09-02T14:45" };
        _response = new FechaHoraResponse { FechaHora = "2025-09-02T14:45", EsConfigurada = true };
    }

    [TestMethod]
    public void ObtenerFechaHoraActual_LlamaCorrectamenteAlServicio_EntoncesRetornaOkConResponse()
    {
        // Arrange
        var now = new DateTime(2025, 9, 2, 14, 45, 0);
        _fechaMock.Setup(s => s.ObtenerAhora()).Returns(now);
        _fechaMock.Setup(s => s.LaHoraEsConfigurada()).Returns(true);

        // Act
        var resp = _controllerFecha.ObtenerFechaHoraActual();

        // Assert
        var ok = resp as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.IsInstanceOfType(ok, typeof(OkObjectResult));
        var dto = ok.Value as FechaHoraResponse;
        Assert.IsNotNull(dto);
        Assert.AreEqual("2025-09-02T14:45", dto.FechaHora);
        Assert.IsTrue(dto.EsConfigurada);
        _fechaMock.Verify(s => s.ObtenerAhora(), Times.Once);
        _fechaMock.Verify(s => s.LaHoraEsConfigurada(), Times.Once);
        _fechaMock.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ConfigurarFechaHora_FormatoValido_EntoncesLlamaServicioYRetornaNoContent()
    {
        // Arrange
        var esperado = new DateTime(2025, 9, 2, 14, 45, 0);
        _fechaMock.Setup(s => s.ConfigurarFechaHora(esperado.ToString()));

        // Act
        var resp = _controllerFecha.ConfigurarFechaHora(_request);

        // Assert
        Assert.IsInstanceOfType(resp, typeof(NoContentResult));
        _fechaMock.Verify(s => s.ConfigurarFechaHora(esperado.ToString()), Times.Once);
        _fechaMock.VerifyNoOtherCalls();
    }
}
