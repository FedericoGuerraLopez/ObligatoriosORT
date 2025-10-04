using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;

namespace ServiciosTest;

[TestClass]
public class TicketServicioTest
{
    private Ticket _ticket = null!;
    private TicketServicio _ticketServicio = null!;
    private Mock<IRepoTicket> _ticketServicioMock = null!;

    [TestInitialize]
    public void OnTestInitialize()
    {
        _ticketServicioMock = new Mock<IRepoTicket>(MockBehavior.Strict);
        _ticketServicio = new TicketServicio(_ticketServicioMock.Object);
        _ticket = new Ticket();
    }

    [TestMethod]
    public void CrearTicket_CuandoTicketEsValido_EntoncesRetornaQrCorrectamente()
    {
        var qrEsperado = Guid.NewGuid();
        _ticketServicioMock.Setup(x => x.CrearTicket(_ticket)).Returns(qrEsperado);
        Guid qrRetorno = _ticketServicio.CrearTicket(_ticket);
        Assert.AreEqual(qrEsperado, qrRetorno);
        _ticketServicioMock.Verify(x => x.CrearTicket(_ticket), Times.Once);
    }

    [TestMethod]
    public void CrearTicket_CuandoTicketEsNull_EntoncesLanzaExcepcion()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _ticketServicio.CrearTicket(null!));
        _ticketServicioMock.Verify(x => x.CrearTicket(It.IsAny<Ticket>()), Times.Never);
    }

    [TestMethod]
    public void EliminarTicket_CuandoTicketExiste_EntoncesLoEliminaCorrectamente()
    {
        var qrEliminar = Guid.NewGuid();
        _ticketServicioMock.Setup(x => x.ExisteTicket(qrEliminar)).Returns(true);
        _ticketServicioMock.Setup(x => x.EliminarTicket(qrEliminar));
        _ticketServicio.EliminarTicket(qrEliminar);
        _ticketServicioMock.Verify(x => x.ExisteTicket(qrEliminar), Times.Once);
        _ticketServicioMock.Verify(x => x.EliminarTicket(qrEliminar), Times.Once);
    }

    [TestMethod]
    public void EliminarTicket_CuandoTicketNoExiste_EntoncesLanzaExcepcion()
    {
        var qrInexistente = Guid.NewGuid();
        _ticketServicioMock.Setup(x => x.ExisteTicket(qrInexistente)).Returns(false);
        Assert.ThrowsException<InvalidOperationException>(() => _ticketServicio.EliminarTicket(qrInexistente));
        _ticketServicioMock.Verify(x => x.ExisteTicket(qrInexistente), Times.Once);
        _ticketServicioMock.Verify(x => x.EliminarTicket(qrInexistente), Times.Never);
    }

    [TestMethod]
    public void ModificarTicket_CuandoTicketNoExiste_EntoncesLanzaExcepcion()
    {
        var qrInexistente = Guid.NewGuid();
        _ticketServicioMock.Setup(repo => repo.ExisteTicket(qrInexistente)).Returns(false);
        Assert.ThrowsException<InvalidOperationException>(() =>
            _ticketServicio.ModificarTicket(qrInexistente, _ticket));
        _ticketServicioMock.Verify(repo => repo.ExisteTicket(qrInexistente), Times.Once);
        _ticketServicioMock.Verify(repo => repo.ModificarTicket(It.IsAny<Guid>(), It.IsAny<Ticket>()), Times.Never);
    }

    [TestMethod]
    public void ModificarTicket_CuandoTicketExiste_EntoncesModificaCorrectamente()
    {
        var qrTicket = Guid.NewGuid();
        var ticketExistente = new Ticket("General", DateTime.Now, null);
        var ticketNuevo = new Ticket("General", DateTime.Now.AddDays(1), null);
        _ticketServicioMock.Setup(repo => repo.ExisteTicket(qrTicket)).Returns(true);
        _ticketServicioMock.Setup(repo => repo.ObtenerTicketPorQr(qrTicket)).Returns(ticketExistente);
        _ticketServicioMock.Setup(repo => repo.ModificarTicket(qrTicket, It.IsAny<Ticket>()));
        _ticketServicio.ModificarTicket(qrTicket, ticketNuevo);
        _ticketServicioMock.Verify(repo => repo.ModificarTicket(qrTicket, ticketExistente), Times.Once);
        _ticketServicioMock.Verify(repo => repo.ExisteTicket(qrTicket), Times.Once);
        _ticketServicioMock.Verify(repo => repo.ObtenerTicketPorQr(qrTicket), Times.Once);
    }

    [TestMethod]
    public void ObtenerTicketPorQr_CuandoTicketExiste_EntoncesRetornaTicket()
    {
        var qrTicket = Guid.NewGuid();
        _ticketServicioMock.Setup(repo => repo.ExisteTicket(qrTicket)).Returns(true);
        _ticketServicioMock.Setup(repo => repo.ObtenerTicketPorQr(qrTicket)).Returns(_ticket);
        Ticket? ticketRecibido = _ticketServicio.ObtenerTicketPorQr(qrTicket);
        Assert.AreEqual(_ticket, ticketRecibido);
        _ticketServicioMock.Verify(repo => repo.ExisteTicket(qrTicket), Times.Once);
        _ticketServicioMock.Verify(repo => repo.ObtenerTicketPorQr(qrTicket), Times.Once);
    }

    [TestMethod]
    public void ObtenerTicketPorQr_CuandoTicketNoExiste_EntoncesLanzaExcepcion()
    {
        var qrInexistente = Guid.NewGuid();
        _ticketServicioMock.Setup(repo => repo.ExisteTicket(qrInexistente)).Returns(false);
        Assert.ThrowsException<InvalidOperationException>(() => _ticketServicio.ObtenerTicketPorQr(qrInexistente));
        _ticketServicioMock.Verify(repo => repo.ExisteTicket(qrInexistente), Times.Once);
        _ticketServicioMock.Verify(repo => repo.ObtenerTicketPorQr(qrInexistente), Times.Never);
    }

    [TestMethod]
    public void ObtenerTickets_CuandoHayTickets_EntoncesRetornaLista()
    {
        var listaEsperada = new List<Ticket> { _ticket };
        _ticketServicioMock.Setup(metodoRepo => metodoRepo.ObtenerTickets()).Returns(listaEsperada);
        List<Ticket> listaRetorno = _ticketServicio.ObtenerTickets();
        _ticketServicioMock.Verify(metodoRepo => metodoRepo.ObtenerTickets(), Times.Once);
        CollectionAssert.AreEqual(listaEsperada, listaRetorno);
    }

    [TestMethod]
    public void ObtenerTickets_CuandoNoHayTickets_EntoncesRetornaListaVacia()
    {
        _ticketServicioMock.Setup(metodoRepo => metodoRepo.ObtenerTickets()).Returns([]);
        List<Ticket> listaRetorno = _ticketServicio.ObtenerTickets();
        _ticketServicioMock.Verify(metodoRepo => metodoRepo.ObtenerTickets(), Times.Once);
        Assert.AreEqual(0, listaRetorno.Count);
    }
}
