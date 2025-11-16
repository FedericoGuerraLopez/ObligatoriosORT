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
        var retorno = Guid.NewGuid();
        _visitaMock.Setup(s => s.CrearVisita(_visitaRequest.UsuarioId, _visitaRequest.AtraccionId)).Returns(retorno);

        IActionResult controllerResponse = _controllerVisita.CrearVisita(_visitaRequest);
        IActionResult resultado = controllerResponse;

        Assert.IsInstanceOfType(resultado, typeof(CreatedResult));
    }

    [TestMethod]
    public void ObtenerVisitaPorID_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        var id = Guid.NewGuid();
        _visitaMock.Setup(s => s.ObtenerVisita(id)).Returns(_visita);

        IActionResult controllerResponse = _controllerVisita.ObtenerVisita(id);
        var resultado = controllerResponse as ObjectResult;

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
    }

    [TestMethod]
    public void MarcarSalida_LlamaCorrectamenteAlServicio_EntoncesRetornaNoContent()
    {
        var visitaId = Guid.NewGuid();
        _visitaMock.Setup(s => s.MarcarSalida(visitaId));

        IActionResult controllerResponse = _controllerVisita.MarcarSalida(visitaId);

        Assert.IsInstanceOfType(controllerResponse, typeof(NoContentResult));
        _visitaMock.Verify(s => s.MarcarSalida(visitaId), Times.Once);
    }
}
