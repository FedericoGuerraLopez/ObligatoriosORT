using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;
[TestClass]
public class VisitaControllerTest
{
    private static Mock<IVisitaServicio> _visitaMock = new(MockBehavior.Strict);
    private Visita _visita = null!;
    private VisitaRequest _visitaRequest = null!;
    private VisitaController _controllerVisita = new(_visitaMock.Object);

    [TestInitialize]
    public void OnInitialized()
    {
        _visitaMock = new Mock<IVisitaServicio>(MockBehavior.Strict);
        _visitaRequest = new VisitaRequest
        {
            UsuarioId = Guid.NewGuid(),
            AtraccionId = Guid.NewGuid()
        };
        _controllerVisita = new VisitaController(_visitaMock.Object);
        _visita = new Visita(); // usar constructor por defecto, como pediste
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
}
}
