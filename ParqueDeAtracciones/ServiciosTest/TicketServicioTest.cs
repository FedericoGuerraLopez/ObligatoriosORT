using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;

namespace ServiciosTest;

[TestClass]
public class TicketServicioTest
{
    private Mock<IRepoTicket> _ticketServicioMock = null!;
    private TicketServicio _ticketServicio = null!;
    private Ticket _ticket = null!;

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
        throw new NotImplementedException();
    }
}
