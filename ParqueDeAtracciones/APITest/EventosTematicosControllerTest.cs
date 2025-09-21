using API.Controllers;
using Dominio;
using Modelos.Request;
using Modelos.Response;
using Moq;
using Servicios;

namespace APITest;

[TestClass]
public class EventosTematicosControllerTest
{
    private static Mock<IEventosTematicosServicio> _eventosTematicosMock = new Mock<IEventosTematicosServicio>(MockBehavior.Strict);
    private EventosTematicosRequest _eventosTematicosRequest = null;
    private EventosTematicosController _eventosTematicosController = null;
    private EventosTematicosResponse _eventosTematicosResponse = null;
    private EventosTematicos _eventosTematico = null;

    [TestInitialize]
    public void Inicializar()
    {
        _eventosTematicosMock = new Mock<IEventosTematicosServicio>(MockBehavior.Strict);
        _eventosTematicosRequest = new EventosTematicosRequest();
        _eventosTematicosResponse = new EventosTematicosResponse();
        _eventosTematicosController = new EventosTematicosController(_eventosTematicosMock.Object);
        _eventosTematico = new EventosTematicos();
    }
}
