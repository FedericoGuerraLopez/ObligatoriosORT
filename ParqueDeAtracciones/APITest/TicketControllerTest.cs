using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;

[TestClass]
public class TicketControllerTest
{
    private Ticket _ticket = null!;
    private TicketController _ticketController = null!;
    private TicketRequest _ticketRequestEventoEspecial = null!;
    private TicketRequest _ticketRequestGeneral = null!;
    private Mock<ITicketServicio> _ticketServicioMock = null!;
    private Guid _token;

    [TestInitialize]
    public void OnTestInitialize()
    {
        _ticketServicioMock = new Mock<ITicketServicio>(MockBehavior.Strict);
        _ticketController = new TicketController(_ticketServicioMock.Object);
        _ticketRequestGeneral = new TicketRequest("General", DateTime.Now, null);
        _ticketRequestEventoEspecial = new TicketRequest("Evento Especial", DateTime.Now, Guid.NewGuid());
        _ticket = new Ticket();
        _token = Guid.NewGuid();
    }

    [TestMethod]
    public void CrearTicket_CuandoEsTicketGeneral_EntoncesRetornaCreated()
    {
        var qrEsperado = Guid.NewGuid();
        _ticketServicioMock.Setup(s => s.CrearTicketParaUsuarioAutenticado(It.IsAny<Ticket>(), null, _token))
            .Returns(qrEsperado);
        IActionResult resultado = _ticketController.CrearTicket(_ticketRequestGeneral, _token);
        Assert.IsInstanceOfType(resultado, typeof(CreatedResult));
        Assert.AreEqual(qrEsperado, ((CreatedResult)resultado).Value);
        _ticketServicioMock.Verify(s => s.CrearTicketParaUsuarioAutenticado(It.IsAny<Ticket>(), null, _token),
            Times.Once);
    }

    [TestMethod]
    public void CrearTicket_CuandoEsTicketEventoEspecial_EntoncesRetornaCreated()
    {
        var qrEsperado = Guid.NewGuid();
        _ticketServicioMock
            .Setup(s => s.CrearTicketParaUsuarioAutenticado(It.IsAny<Ticket>(),
                _ticketRequestEventoEspecial.EventoTematicoId, _token)).Returns(qrEsperado);
        IActionResult resultado = _ticketController.CrearTicket(_ticketRequestEventoEspecial, _token);
        Assert.IsInstanceOfType(resultado, typeof(CreatedResult));
        Assert.AreEqual(qrEsperado, ((CreatedResult)resultado).Value);
        _ticketServicioMock.Verify(
            s => s.CrearTicketParaUsuarioAutenticado(It.IsAny<Ticket>(), _ticketRequestEventoEspecial.EventoTematicoId,
                _token), Times.Once);
    }

    [TestMethod]
    public void CrearTicket_CuandoSeInvoca_EntoncesLlamaAToEntity()
    {
        var qrEsperado = Guid.NewGuid();
        _ticketServicioMock
            .Setup(s => s.CrearTicketParaUsuarioAutenticado(
                It.Is<Ticket>(t => t.Tipo == _ticketRequestGeneral.Tipo && t.EventoTematico == null), null, _token))
            .Returns(qrEsperado);
        _ticketController.CrearTicket(_ticketRequestGeneral, _token);
        _ticketServicioMock.Verify(
            s => s.CrearTicketParaUsuarioAutenticado(
                It.Is<Ticket>(t =>
                    t.Tipo == _ticketRequestGeneral.Tipo && t.FechaDeVisita == _ticketRequestGeneral.FechaVisita &&
                    t.EventoTematico == null), null, _token), Times.Once);
    }

    [TestMethod]
    public void EliminarTicket_CuandoSeInvoca_EntoncesRetornaNoContent()
    {
        var idTicketBorrar = Guid.NewGuid();
        _ticketServicioMock.Setup(s => s.EliminarTicket(idTicketBorrar));
        IActionResult resultado = _ticketController.EliminarTicket(idTicketBorrar);
        Assert.IsInstanceOfType(resultado, typeof(NoContentResult));
        _ticketServicioMock.Verify(s => s.EliminarTicket(idTicketBorrar), Times.Once);
    }

    [TestMethod]
    public void ModificarTicket_CuandoSeInvoca_EntoncesRetornaNoContent()
    {
        var qrTicket = Guid.NewGuid();
        _ticketServicioMock.Setup(s => s.ModificarTicket(qrTicket, It.IsAny<Ticket>()));
        IActionResult resultado = _ticketController.ModificarTicket(qrTicket, _ticketRequestGeneral);
        Assert.IsInstanceOfType(resultado, typeof(NoContentResult));
        _ticketServicioMock.Verify(
            s => s.ModificarTicket(qrTicket, It.Is<Ticket>(t => t.Tipo == _ticketRequestGeneral.Tipo)), Times.Once);
    }

    [TestMethod]
    public void ModificarTicket_CuandoSeInvoca_EntoncesLlamaAToEntity()
    {
        var qrTicket = Guid.NewGuid();
        _ticketServicioMock.Setup(s => s.ModificarTicket(qrTicket, It.IsAny<Ticket>()));
        _ticketController.ModificarTicket(qrTicket, _ticketRequestGeneral);
        _ticketServicioMock.Verify(
            s => s.ModificarTicket(qrTicket,
                It.Is<Ticket>(t =>
                    t.Tipo == _ticketRequestGeneral.Tipo && t.FechaDeVisita == _ticketRequestGeneral.FechaVisita)),
            Times.Once);
    }

    [TestMethod]
    public void ObtenerTicket_CuandoSeInvoca_EntoncesRetornaOkConTicketResponse()
    {
        var qrTicket = Guid.NewGuid();
        _ticketServicioMock.Setup(s => s.ObtenerTicketPorQr(qrTicket)).Returns(_ticket);
        IActionResult resultado = _ticketController.ObtenerTicket(qrTicket);
        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = (OkObjectResult)resultado;
        Assert.IsNotNull(okResult.Value);
        _ticketServicioMock.Verify(s => s.ObtenerTicketPorQr(qrTicket), Times.Once);
    }

    [TestMethod]
    public void ObtenerTickets_CuandoHayTickets_EntoncesRetornaOkConLista()
    {
        var listaTickets = new List<Ticket> { _ticket };
        _ticketServicioMock.Setup(s => s.ObtenerTickets()).Returns(listaTickets);
        IActionResult resultado = _ticketController.ObtenerTickets();
        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = (OkObjectResult)resultado;
        Assert.IsNotNull(okResult.Value);
        _ticketServicioMock.Verify(s => s.ObtenerTickets(), Times.Once);
    }

    [TestMethod]
    public void ObtenerTickets_CuandoNoHayTickets_EntoncesRetornaListaVacia()
    {
        _ticketServicioMock.Setup(s => s.ObtenerTickets()).Returns([]);
        IActionResult resultado = _ticketController.ObtenerTickets();
        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = (OkObjectResult)resultado;
        var lista = okResult.Value as List<TicketResponse>;
        Assert.IsNotNull(lista);
        Assert.AreEqual(0, lista.Count);
        _ticketServicioMock.Verify(s => s.ObtenerTickets(), Times.Once);
    }
}
