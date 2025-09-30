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

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevoTicket_CuandoTipoEsNull_EntonceslanzaExcepcion()
    {
        Ticket ticket = new Ticket();
        ticket.Tipo = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevoTicket_CuandoTipoEsGeneral_EntoncesAsignarCorrectamente()
    {
        throw new NotImplementedException();
    }
}
