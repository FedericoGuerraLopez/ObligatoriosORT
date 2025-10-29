using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;
using Servicios.Interfaces;

namespace ServiciosTest;

[TestClass]
public class TicketServicioTest
{
    private Mock<IEventosTematicosServicio> _eventoServicioMock = null!;
    private Mock<ISesionServicio> _sesionServicioMock = null!;
    private Ticket _ticket = null!;
    private Mock<IRepoTicket> _ticketRepoMock = null!;
    private TicketServicio _ticketServicio = null!;
    private Guid _token;
    private Usuario _usuario = null!;
    private Guid _usuarioId;
    private Mock<IUsuarioServicio> _usuarioServicio = null!;

    [TestInitialize]
    public void OnTestInitialize()
    {
        _ticketRepoMock = new Mock<IRepoTicket>(MockBehavior.Strict);
        _usuarioServicio = new Mock<IUsuarioServicio>(MockBehavior.Strict);
        _sesionServicioMock = new Mock<ISesionServicio>(MockBehavior.Strict);
        _eventoServicioMock = new Mock<IEventosTematicosServicio>(MockBehavior.Strict);

        _ticketServicio = new TicketServicio(
            _ticketRepoMock.Object,
            _usuarioServicio.Object,
            _sesionServicioMock.Object,
            _eventoServicioMock.Object);

        _ticket = new Ticket();
        _token = Guid.NewGuid();
        _usuarioId = Guid.NewGuid();
        _usuario = new Usuario("Juan", "Perez", "juanperez@gmail.com", "Password1!");
        typeof(Usuario).GetProperty("Nfc")!.SetValue(_usuario, _usuarioId);
    }

    [TestMethod]
    public void CrearTicketParaUsuarioAutenticado_CuandoTicketGeneralEsValido_EntoncesRetornaQrCorrectamente()
    {
        var qrEsperado = Guid.NewGuid();
        _sesionServicioMock.Setup(s => s.ObtenerUsuarioIdPorToken(_token)).Returns(_usuario);
        _usuarioServicio.Setup(r => r.ExisteUsuario(_usuarioId)).Returns(true);
        _ticketRepoMock.Setup(r => r.CrearTicket(_ticket)).Returns(qrEsperado);
        _usuarioServicio.Setup(r => r.ObtenerUsuarioPorID(_usuarioId)).Returns(_usuario);
        _usuarioServicio.Setup(r => r.ModificarUsuario(_usuarioId, It.IsAny<Usuario>()));
        Guid qrRetorno = _ticketServicio.CrearTicketParaUsuarioAutenticado(_ticket, null, _token);
        Assert.AreEqual(qrEsperado, qrRetorno);
        _sesionServicioMock.Verify(s => s.ObtenerUsuarioIdPorToken(_token), Times.Once);
        _usuarioServicio.Verify(r => r.ExisteUsuario(_usuarioId), Times.Once);
        _ticketRepoMock.Verify(r => r.CrearTicket(_ticket), Times.Once);
        _usuarioServicio.Verify(r => r.ObtenerUsuarioPorID(_usuarioId), Times.Once);
        _usuarioServicio.Verify(r => r.ModificarUsuario(_usuarioId, It.IsAny<Usuario>()), Times.Once);
    }

    [TestMethod]
    public void CrearTicketParaUsuarioAutenticado_CuandoTicketEsNull_EntoncesLanzaExcepcion()
    {
        Assert.ThrowsException<ArgumentNullException>(() =>
            _ticketServicio.CrearTicketParaUsuarioAutenticado(null!, null, _token));
    }

    [TestMethod]
    public void CrearTicketParaUsuarioAutenticado_CuandoUsuarioNoExiste_EntoncesLanzaExcepcion()
    {
        _sesionServicioMock.Setup(s => s.ObtenerUsuarioIdPorToken(_token)).Returns(_usuario);
        _usuarioServicio.Setup(r => r.ExisteUsuario(_usuarioId)).Returns(false);

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _ticketServicio.CrearTicketParaUsuarioAutenticado(_ticket, null, _token));
        _sesionServicioMock.Verify(s => s.ObtenerUsuarioIdPorToken(_token), Times.Once);
        _usuarioServicio.Verify(r => r.ExisteUsuario(_usuarioId), Times.Once);
    }

    [TestMethod]
    public void CrearTicketParaUsuarioAutenticado_EventoEspecialSinEventoId_LanzaExcepcion()
    {
        var ticketEventoEspecial = new Ticket("Evento Especial", DateTime.Now.AddDays(1), null);

        _sesionServicioMock.Setup(s => s.ObtenerUsuarioIdPorToken(_token)).Returns(_usuario);
        _usuarioServicio.Setup(r => r.ExisteUsuario(_usuarioId)).Returns(true);

        InvalidOperationException excepcion = Assert.ThrowsException<InvalidOperationException>(() =>
            _ticketServicio.CrearTicketParaUsuarioAutenticado(ticketEventoEspecial, null, _token));
        Assert.IsTrue(excepcion.Message.Contains("debe especificar un evento temático"));
    }

    [TestMethod]
    public void CrearTicketParaUsuarioAutenticado_EventoEspecialConEventoValido_CreaCorrectamente()
    {
        var eventoId = Guid.NewGuid();
        var evento = new EventoTematico("Concierto", DateTime.Now.AddDays(1), 10, 100);
        typeof(EventoTematico).GetProperty("Id")!.SetValue(evento, eventoId);
        var ticketEventoEspecial = new Ticket("Evento Especial", evento.FechaHora, null);
        var qrEsperado = Guid.NewGuid();
        _sesionServicioMock.Setup(s => s.ObtenerUsuarioIdPorToken(_token)).Returns(_usuario);
        _usuarioServicio.Setup(r => r.ExisteUsuario(_usuarioId)).Returns(true);
        _eventoServicioMock.Setup(e => e.ObtenerEventoTematico(eventoId)).Returns(evento);
        _eventoServicioMock.Setup(e => e.DecrementarAforoEvento(eventoId));
        _ticketRepoMock.Setup(r => r.CrearTicket(ticketEventoEspecial)).Returns(qrEsperado);
        _usuarioServicio.Setup(r => r.ObtenerUsuarioPorID(_usuarioId)).Returns(_usuario);
        _usuarioServicio.Setup(r => r.ModificarUsuario(_usuarioId, It.IsAny<Usuario>()));

        Guid resultado = _ticketServicio.CrearTicketParaUsuarioAutenticado(ticketEventoEspecial, eventoId, _token);

        Assert.AreEqual(qrEsperado, resultado);
        Assert.IsNotNull(ticketEventoEspecial.EventoTematico);
        Assert.AreEqual(eventoId, ticketEventoEspecial.EventoTematico.Id);
        _eventoServicioMock.Verify(e => e.ObtenerEventoTematico(eventoId), Times.Once);
        _eventoServicioMock.Verify(e => e.DecrementarAforoEvento(eventoId), Times.Once);
    }

    [TestMethod]
    public void CrearTicketParaUsuarioAutenticado_TicketGeneralConEventoId_LanzaExcepcion()
    {
        var ticketGeneral = new Ticket("General", DateTime.Now.AddDays(1), null);
        var eventoId = Guid.NewGuid();
        _sesionServicioMock.Setup(s => s.ObtenerUsuarioIdPorToken(_token)).Returns(_usuario);
        _usuarioServicio.Setup(r => r.ExisteUsuario(_usuarioId)).Returns(true);

        InvalidOperationException excepcion = Assert.ThrowsException<InvalidOperationException>(() =>
            _ticketServicio.CrearTicketParaUsuarioAutenticado(ticketGeneral, eventoId, _token));

        Assert.IsTrue(excepcion.Message.Contains("General' no debe tener un evento"));
    }

    [TestMethod]
    public void ObtenerTicketPorQr_CuandoTicketExiste_EntoncesRetornaTicket()
    {
        var qrTicket = Guid.NewGuid();
        _ticketRepoMock.Setup(repo => repo.ExisteTicket(qrTicket)).Returns(true);
        _ticketRepoMock.Setup(repo => repo.ObtenerTicketPorQr(qrTicket)).Returns(_ticket);

        Ticket ticketRecibido = _ticketServicio.ObtenerTicketPorQr(qrTicket);

        Assert.AreEqual(_ticket, ticketRecibido);
        _ticketRepoMock.Verify(repo => repo.ExisteTicket(qrTicket), Times.Once);
        _ticketRepoMock.Verify(repo => repo.ObtenerTicketPorQr(qrTicket), Times.Once);
    }

    [TestMethod]
    public void ObtenerTicketPorQr_CuandoTicketNoExiste_EntoncesLanzaExcepcion()
    {
        var qrInexistente = Guid.NewGuid();
        _ticketRepoMock.Setup(repo => repo.ExisteTicket(qrInexistente)).Returns(false);

        Assert.ThrowsException<InvalidOperationException>(() => _ticketServicio.ObtenerTicketPorQr(qrInexistente));

        _ticketRepoMock.Verify(repo => repo.ExisteTicket(qrInexistente), Times.Once);
        _ticketRepoMock.Verify(repo => repo.ObtenerTicketPorQr(qrInexistente), Times.Never);
    }

    [TestMethod]
    public void ObtenerTickets_CuandoHayTickets_EntoncesRetornaLista()
    {
        var listaEsperada = new List<Ticket> { _ticket };
        _ticketRepoMock.Setup(metodoRepo => metodoRepo.ObtenerTickets()).Returns(listaEsperada);

        List<Ticket> listaRetorno = _ticketServicio.ObtenerTickets();

        _ticketRepoMock.Verify(metodoRepo => metodoRepo.ObtenerTickets(), Times.Once);
        CollectionAssert.AreEqual(listaEsperada, listaRetorno);
    }

    [TestMethod]
    public void ObtenerTickets_CuandoNoHayTickets_EntoncesRetornaListaVacia()
    {
        _ticketRepoMock.Setup(metodoRepo => metodoRepo.ObtenerTickets()).Returns([]);

        List<Ticket> listaRetorno = _ticketServicio.ObtenerTickets();

        _ticketRepoMock.Verify(metodoRepo => metodoRepo.ObtenerTickets(), Times.Once);
        Assert.AreEqual(0, listaRetorno.Count);
    }
}
