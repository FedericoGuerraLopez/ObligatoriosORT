using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;

[TestClass]
public class EventosTematicosControllerTest
{
    private EventoTematico _eventosTematico = null!;
    private List<EventoTematico> _eventosTematicos = null!;
    private EventosTematicosController _eventosTematicosController = null!;
    private Mock<IEventosTematicosServicio> _eventosTematicosMock = null!;
    private EventosTematicosRequest _eventosTematicosRequest = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _eventosTematicosMock = new Mock<IEventosTematicosServicio>(MockBehavior.Strict);
        var atraccionId1 = Guid.NewGuid();
        var atraccionId2 = Guid.NewGuid();
        var atraccionesIds = new List<Guid> { atraccionId1, atraccionId2 };
        _eventosTematicosRequest = new EventosTematicosRequest(
            "evento1",
            DateTime.Now,
            3,
            5,
            atraccionesIds);
        _eventosTematicosController = new EventosTematicosController(_eventosTematicosMock.Object);
        _eventosTematico = new EventoTematico();
        _eventosTematicos = [];
    }

    [TestMethod]
    public void AgregarEventosTematico_LlamaCorrectamenteAlServicio_SeAgregaCorrectamente()
    {
        var ret = Guid.NewGuid();
        _eventosTematicosMock.Setup(logic =>
                logic.AgregarEventoTematico(It.IsAny<EventoTematico>(), It.IsAny<List<Guid>?>()))
            .Returns(ret);
        IActionResult controllerResponde = _eventosTematicosController.AgregarEventoTematico(_eventosTematicosRequest);
        Assert.IsInstanceOfType(controllerResponde, typeof(CreatedResult));
        var createdResult = (CreatedResult)controllerResponde;
        Assert.AreEqual(ret, createdResult.Value);
    }

    [TestMethod]
    public void BorrarEventoTematico_LlamaCorrectamenteAlServicio_SeBorroCorrectamente()
    {
        var borrar = Guid.NewGuid();
        _eventosTematicosMock.Setup(s => s.EliminarEventoTematico(borrar));
        IActionResult resp = _eventosTematicosController.EliminarEventoTematico(borrar);
        Assert.IsInstanceOfType(resp, typeof(NoContentResult));
        _eventosTematicosMock.Verify(s => s.EliminarEventoTematico(borrar), Times.Once);
    }

    [TestMethod]
    public void ObtenerTodosLosEventosTematicos_LlamaCorrectamente_EntoncesRetornaCorrectamente()
    {
        _eventosTematicosMock.Setup(logic => logic.ObtenerTodosLosEventosTematicos()).Returns(_eventosTematicos);
        IActionResult controllerResponde = _eventosTematicosController.ObtenerTodosLosEventosTematicos();
        Assert.IsInstanceOfType(controllerResponde, typeof(OkObjectResult));
        _eventosTematicosMock.Verify(logic => logic.ObtenerTodosLosEventosTematicos(), Times.Once);
    }

    [TestMethod]
    public void ObtenerEventoTematicoPorID_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        var id = Guid.NewGuid();
        _eventosTematicosMock.Setup(logic => logic.ObtenerEventoTematico(id)).Returns(_eventosTematico);
        IActionResult controllerResponde = _eventosTematicosController.ObtenerEventoTematico(id);
        Assert.IsInstanceOfType(controllerResponde, typeof(OkObjectResult));
        _eventosTematicosMock.Verify(logic => logic.ObtenerEventoTematico(id), Times.Once);
    }
}
