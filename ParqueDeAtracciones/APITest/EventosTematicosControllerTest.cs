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
    private static Mock<IEventosTematicosServicio> _eventosTematicosMock = new Mock<IEventosTematicosServicio>(MockBehavior.Strict);
    private EventosTematicosRequest _eventosTematicosRequest;
    private EventosTematicosController _eventosTematicosController;
    private EventoTematico _eventosTematico;
    private List<EventoTematico> _eventosTematicos;

    public EventosTematicosControllerTest(EventosTematicosRequest eventosTematicosRequest, EventosTematicosController eventosTematicosController, EventoTematico eventosTematico, List<EventoTematico> eventosTematicos)
    {
        _eventosTematicosRequest = eventosTematicosRequest;
        _eventosTematicosController = eventosTematicosController;
        _eventosTematico = eventosTematico;
        _eventosTematicos = eventosTematicos;
    }

    [TestInitialize]
    public void Inicializar()
    {
        _eventosTematicosMock = new Mock<IEventosTematicosServicio>(MockBehavior.Strict);
        _eventosTematicosRequest = new EventosTematicosRequest("evento1", DateTime.Now, 3, 5, null);
        _eventosTematicosController = new EventosTematicosController(_eventosTematicosMock.Object);
        _eventosTematico = new EventoTematico();
        _eventosTematicos = new List<EventoTematico>();
    }

    [TestMethod]
    public void AgregarEventosTematico_LlamaCorrectamenteAlServicio_SeAgregaCorrectamente()
    {
        Guid ret = Guid.NewGuid();
        _eventosTematicosMock.Setup(logic => logic.AgregarEventoTematico(It.IsAny<EventoTematico>())).Returns(ret);
        var controllerResponde = _eventosTematicosController.AgregarEventoTematico(_eventosTematicosRequest);
        var result = controllerResponde as ObjectResult;
        Assert.IsInstanceOfType(result, typeof(CreatedResult));
    }

    [TestMethod]

    public void BorrarEventoTematico_LlamaCorrectamenteAlServicio_SeBorroCorrectamente()
    {
        Guid borrar = Guid.NewGuid();
        _eventosTematicosMock.Setup(s => s.EliminarEventoTematico(borrar));
        var resp = _eventosTematicosController.EliminarEventoTematico(borrar);
        Assert.IsInstanceOfType(resp, typeof(NoContentResult));
    }

    [TestMethod]

    public void ObtenerEventoTematicoPorID_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        Guid id = Guid.NewGuid();
        _eventosTematicosMock.Setup(logic => logic.ObtenerEventoTematico(It.IsAny<Guid>())).Returns(_eventosTematico);
        var controllerResponde = _eventosTematicosController.ObtenerEventoTematico(id);
        var result = controllerResponde as ObjectResult;
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    [TestMethod]

    public void ObtenerTodosLosEventosTematicos_LlamaCorrectamente_EntoncesRetornaCorrectamente()
    {
        _eventosTematicosMock.Setup(logic => logic.ObtenerTodosLosEventosTematicos()).Returns(_eventosTematicos);
        var controllerResponde = _eventosTematicosController.ObtenerTodosLosEventosTematicos();
        var result = controllerResponde as ObjectResult;
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }
}
