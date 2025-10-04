using Dominio;
using Microsoft.AspNetCore.Mvc;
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
    private Guid _token;

    [TestInitialize]
    public void OnTestInitialize()
    {
        _ticketServicioMock = new Mock<ITicketServicio>(MockBehavior.Strict);
        _ticketController = new TicketController(_ticketServicioMock.Object);
        _atraccionRequest = new AtraccionRequest("hola", "Simulador", "chau", 18, 10, 5, 0);
        _atraccionRequests = [_atraccionRequest];
        _eventosTematicosRequest = new EventosTematicosRequest("evento1", DateTime.Now, 3, 5, _atraccionRequests);
        _ticketRequest = new TicketRequest("Evento Especial", DateTime.Now, _eventosTematicosRequest);
        _ticket = new Ticket();
        _token = Guid.NewGuid();
    }

    [TestMethod]
    public void CrearTicket_LlamaCorrectamenteAlServicio_EntoncesRetornaCreated()
    {
        var qrEsperadoRetorno = Guid.NewGuid();
        _ticketServicioMock.Setup(metodoInterfaz => metodoInterfaz.CrearTicketParaUsuarioAutenticado(It.IsAny<Ticket>(), _token))
            .Returns(qrEsperadoRetorno);
        IActionResult respuestaController = _ticketController.CrearTicket(_ticketRequest, _token);
        _ticketServicioMock.Verify(metodoInterfaz => metodoInterfaz.CrearTicketParaUsuarioAutenticado(It.IsAny<Ticket>(), _token), Times.Once);
        Assert.IsInstanceOfType(respuestaController, typeof(CreatedResult));
        Assert.AreEqual(qrEsperadoRetorno, ((CreatedResult)respuestaController).Value);
    }

    [TestMethod]
    public void EliminarTicket_LlamaCorrectamenteAlServicio_EntoncesLoEliminaCorrectamente()
    {
        var idTicketBorrar = Guid.NewGuid();
        _ticketServicioMock.Setup(metodoInterfaz => metodoInterfaz.EliminarTicket(idTicketBorrar));
        IActionResult respuestaController = _ticketController.EliminarTicket(idTicketBorrar);
        Assert.IsInstanceOfType(respuestaController, typeof(NoContentResult));
        _ticketServicioMock.Verify(u => u.EliminarTicket(idTicketBorrar), Times.Once);
    }

    [TestMethod]
    public void ModificarTicket_LlamaCorrectamenteAlServicio_EntoncesLoModificaCorrectamente()
    {
        var qrTicketModificar = Guid.NewGuid();
        _ticketServicioMock.Setup(metodoInterfaz =>
            metodoInterfaz.ModificarTicket(qrTicketModificar, It.IsAny<Ticket>()));
        IActionResult respuestaController = _ticketController.ModificarTicket(qrTicketModificar, _ticketRequest);
        Assert.IsInstanceOfType(respuestaController, typeof(NoContentResult));
        _ticketServicioMock.Verify(u => u.ModificarTicket(qrTicketModificar, It.IsAny<Ticket>()), Times.Once);
    }

    [TestMethod]
    public void ObtenerTicketPorQr_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        var qrTicketRetorno = Guid.NewGuid();
        _ticketServicioMock.Setup(metodoInterfaz => metodoInterfaz.ObtenerTicketPorQr(qrTicketRetorno))
            .Returns(_ticket);
        IActionResult respuestaController = _ticketController.ObtenerTicket(qrTicketRetorno);
        Assert.IsInstanceOfType(respuestaController, typeof(OkObjectResult));
        _ticketServicioMock.Verify(u => u.ObtenerTicketPorQr(qrTicketRetorno), Times.Once);
    }

    [TestMethod]
    public void ObtenerTickets_LlamaCorrectamenteAlServicio_EntoncesRetornaLosTicketsCorrectamente()
    {
        _ticketServicioMock.Setup(metodoInterfaz => metodoInterfaz.ObtenerTickets()).Returns([_ticket]);
        IActionResult respuestaController = _ticketController.ObtenerTickets();
        Assert.IsInstanceOfType(respuestaController, typeof(OkObjectResult));
        _ticketServicioMock.Verify(t => t.ObtenerTickets(), Times.Once);
    }
}
