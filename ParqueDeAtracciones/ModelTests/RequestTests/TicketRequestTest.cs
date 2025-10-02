using Dominio;
using Modelos.Request;

namespace ModelTests.RequestTests;

[TestClass]
public class TicketRequestTest
{
    [TestMethod]
    public void NuevoTicketRequest_CuandoConstructorNoEsVacio_EntoncesLoCreaCorrectamente()
    {
        var tipo = "General";
        var fecha = DateTime.Now;
        var ticket = new TicketRequest(tipo, fecha, null);
        ticket.Tipo = tipo;
        ticket.FechaVisita = fecha;
        ticket.EventoRequest = null;
        Assert.IsNotNull(ticket);
        Assert.IsNull(ticket.EventoRequest);
        Assert.AreEqual(tipo, ticket.Tipo);
        Assert.AreEqual(fecha, ticket.FechaVisita);
    }

    [TestMethod]
    public void NuevoTicketRequest_CuandoLlamoAlToEntity_EntoncesCreaTicket()
    {
        var tipo = "General";
        var fecha = DateTime.Now;
        var ticket = new TicketRequest(tipo, fecha, null);
        var ticketDominio = ticket.ToEntity();
        Assert.IsInstanceOfType<Ticket>(ticketDominio);
    }

    [TestMethod]
    public void ToEntity_CuandoTieneEventoRequest_CreaTicketConEventoTematico()
    {
        throw new NotImplementedException();
    }
}
