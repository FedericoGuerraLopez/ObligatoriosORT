using DataAccess.Repositorios.Interfaces;
using Dominio;
using Modelos.Request;
using Modelos.Response;
using Moq;
using Servicios;

namespace ServiciosTest;

[TestClass]

public class EventosTematicosServiciosTest
{
    private static Mock<IRepoEventoTematico> _eventosTematicosMock = new Mock<IRepoEventoTematico>(MockBehavior.Strict);
    private EventosTematicosRequest _eventosTematicosRequest = null;
    private EventosTematicosServicio _eventosTematicosServicio = null;
    private EventosTematicosResponse _eventosTematicosResponse = null;
    private EventoTematico _eventosTematico = null;
    private List <EventoTematico> _eventosTematicos = null;

    [TestInitialize]
    public void Inicializar()
    {
        _eventosTematicosMock = new Mock<IRepoEventoTematico>(MockBehavior.Strict);
        _eventosTematicosRequest = new EventosTematicosRequest();
        _eventosTematicosResponse = new EventosTematicosResponse();
        _eventosTematicosServicio = new EventosTematicosServicio(_eventosTematicosMock.Object);
        _eventosTematico = new EventoTematico();
        _eventosTematicos = new List<EventoTematico>();
    }
}
