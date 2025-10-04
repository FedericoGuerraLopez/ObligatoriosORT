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
        DateTime fecha = DateTime.Now;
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
        DateTime fecha = DateTime.Now;
        var ticket = new TicketRequest(tipo, fecha, null);
        Ticket ticketDominio = ticket.ToEntity();
        Assert.IsInstanceOfType<Ticket>(ticketDominio);
    }

    [TestMethod]
    public void ToEntity_CuandoTieneEventoRequest_CreaTicketConEventoTematico()
    {
        var tipo = "Evento Especial";
        DateTime fecha = DateTime.Now;
        var atraccionRequest = new AtraccionRequest("Montaña", "Montaña rusa", "Desc", 50, 12, 0, 0);
        var eventoRequest = new EventosTematicosRequest("Halloween", DateTime.Now, 100, 50, [atraccionRequest]);
        var ticketRequest = new TicketRequest(tipo, fecha, eventoRequest);
        Ticket ticketDominio = ticketRequest.ToEntity();
        Assert.IsInstanceOfType<Ticket>(ticketDominio);
        Assert.AreEqual(tipo, ticketDominio.Tipo);
        Assert.AreEqual(fecha, ticketDominio.FechaDeVisita);
        Assert.IsNotNull(ticketDominio.EventoTematico);
    }
}
