using Dominio;

namespace DominioTests;

[TestClass]
public class TicketTests
{
    [TestMethod]
    public void NuevoTicket_CuandoConstructorNoEsNulo_EntoncesEsCreado()
    {
        Ticket ticket = new Ticket();
        Assert.IsNotNull(ticket);
    }
}
