using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;

[TestClass]
public class VisitaControllerTest
{
    private static Mock<IVisitaServicio> _visitaMock = new(MockBehavior.Strict);
    private VisitaController _controllerVisita = new(_visitaMock.Object);
    private Visita _visita = null!;
    private VisitaRequest _visitaRequest = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _visitaMock = new Mock<IVisitaServicio>(MockBehavior.Strict);
        _visitaRequest = new VisitaRequest { UsuarioId = Guid.NewGuid(), AtraccionId = Guid.NewGuid() };
        _controllerVisita = new VisitaController(_visitaMock.Object);
        _visita = new Visita();
    }

    [TestMethod]
    public void CrearVisita_LlamaCorrectamenteAlServicio_EntoncesRetornaCreadoCorrectamente()
    {
        var ret = Guid.NewGuid();
        _visitaMock.Setup(s => s.CrearVisita(_visitaRequest.UsuarioId, _visitaRequest.AtraccionId)).Returns(ret);

        IActionResult? controllerResponde = _controllerVisita.CrearVisita(_visitaRequest);
        IActionResult? result = controllerResponde;

        Assert.IsInstanceOfType(result, typeof(CreatedResult));
    }

    [TestMethod]
    public void ObtenerVisitaPorID_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        var id = Guid.NewGuid();
        _visitaMock.Setup(s => s.ObtenerVisita(id)).Returns(_visita);

        IActionResult? controllerResponde = _controllerVisita.ObtenerVisita(id);
        var result = controllerResponde as ObjectResult;

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    [TestMethod]
    public void MarcarSalida_LlamaCorrectamenteAlServicio_EntoncesRetornaNoContent()
    {
        // Arrange
        var visitaId = Guid.NewGuid();
        _visitaMock.Setup(s => s.MarcarSalida(visitaId));

        // Act
        IActionResult? controllerResponde = _controllerVisita.MarcarSalida(visitaId);

        // Assert
        Assert.IsInstanceOfType(controllerResponde, typeof(NoContentResult));
        _visitaMock.Verify(s => s.MarcarSalida(visitaId), Times.Once);
    }
}
