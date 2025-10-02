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
    private Mock<IEventosTematicosServicio>? _eventosTematicosMock;
    private EventosTematicosRequest? _eventosTematicosRequest;
    private EventosTematicosController? _eventosTematicosController;
    private AtraccionRequest _atraccionRequest = null!;
    private List<AtraccionRequest> _atraccionRequests = null!;
    private EventoTematico? _eventosTematico;
    private List<EventoTematico>? _eventosTematicos;
    private EventosTematicosController? _eventosTematicosController;
    private Mock<IEventosTematicosServicio>? _eventosTematicosMock;
    private EventosTematicosRequest? _eventosTematicosRequest;

    [TestInitialize]
    public void OnInitialized()
    {
        _eventosTematicosMock = new Mock<IEventosTematicosServicio>(MockBehavior.Strict);
        _atraccionRequest = new AtraccionRequest("hola", "Simulador", "chau", 18, 10, 5, 0);
        _atraccionRequests = [_atraccionRequest];
        _eventosTematicosRequest = new EventosTematicosRequest("evento1", DateTime.Now, 3, 5, _atraccionRequests);
        _eventosTematicosController = new EventosTematicosController(_eventosTematicosMock.Object);
        _eventosTematico = new EventoTematico();
        _eventosTematicos = [];
    }

    [TestMethod]
    public void AgregarEventosTematico_LlamaCorrectamenteAlServicio_SeAgregaCorrectamente()
    {
        var ret = Guid.NewGuid();
        _eventosTematicosMock?.Setup(logic => logic.AgregarEventoTematico(It.IsAny<EventoTematico>())).Returns(ret);
        IActionResult? controllerResponde =
            _eventosTematicosController?.AgregarEventoTematico(_eventosTematicosRequest!);
        var result = controllerResponde as ObjectResult;
        Assert.IsInstanceOfType(result, typeof(CreatedResult));
    }

    [TestMethod]
    public void BorrarEventoTematico_LlamaCorrectamenteAlServicio_SeBorroCorrectamente()
    {
        var borrar = Guid.NewGuid();
        _eventosTematicosMock?.Setup(s => s.EliminarEventoTematico(borrar));
        IActionResult? resp = _eventosTematicosController?.EliminarEventoTematico(borrar);
        Assert.IsInstanceOfType(resp, typeof(NoContentResult));
    }

    [TestMethod]
    public void ObtenerEventoTematicoPorID_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        var id = Guid.NewGuid();
        _eventosTematicosMock?.Setup(logic => logic.ObtenerEventoTematico(It.IsAny<Guid>())).Returns(_eventosTematico!);
        IActionResult? controllerResponde = _eventosTematicosController?.ObtenerEventoTematico(id);
        var result = controllerResponde as ObjectResult;
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    [TestMethod]
    public void ObtenerTodosLosEventosTematicos_LlamaCorrectamente_EntoncesRetornaCorrectamente()
    {
        _eventosTematicosMock?.Setup(logic => logic.ObtenerTodosLosEventosTematicos()).Returns(_eventosTematicos!);
        IActionResult? controllerResponde = _eventosTematicosController?.ObtenerTodosLosEventosTematicos();
        var result = controllerResponde as ObjectResult;
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }
}
