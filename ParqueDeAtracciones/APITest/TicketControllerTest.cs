using Dominio;
using Modelos.Request;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;

[TestClass]
public class TicketControllerTest
{
    private Mock<ITicketServicio> _ticketServicioMock = null!;
    private TicketController _ticketController = null!;
    private TicketRequest _ticketRequest = null!;
    private EventosTematicosRequest _eventosTematicosRequest = null!;
    private AtraccionRequest _atraccionRequest = null!;
    private List<AtraccionRequest> _atraccionRequests = null!;
    private Ticket _ticket = null!;

    public void OnInitialize()
    {
        _ticketServicioMock = new Mock<ITicketServicio>(MockBehavior.Strict);
        _ticketController = new TicketController(_ticketServicioMock.Object);
        _atraccionRequest = new AtraccionRequest("hola", "Simulador", "chau", 18, 10, 5, 0);
        _atraccionRequests = [_atraccionRequest];
        _eventosTematicosRequest = new EventosTematicosRequest("evento1", DateTime.Now, 3, 5, _atraccionRequests);
        _ticketRequest = new TicketRequest("Evento Especial", DateTime.Now, _eventosTematicosRequest);
        _ticket = new Ticket();
    }

    [TestMethod]
    public void AgregarTicket_LlamaCorrectamenteAlServicio_EntoncesRetornaCreated()
    {
        throw new NotImplementedException();
    }
}
