using Dominio;
using Modelos.Response;

namespace ModelTests.ResponseTests;

[TestClass]
public class TicketResponseTest
{
    [TestMethod]
    public void ConstructorNoVacio_CreaTicketResponseCorrectamente()
    {
        var tipo = "General";
        DateTime fecha = DateTime.Now;
        var ticket = new Ticket(tipo, fecha, null);

        var ticketResponse = new TicketResponse(ticket);

        ticketResponse.Tipo = tipo;
        ticketResponse.Fecha = fecha;
        ticket.EventoTematico = null;
        Assert.IsNotNull(ticket);
        Assert.AreEqual(tipo, ticketResponse.Tipo);
        Assert.AreEqual(fecha, ticketResponse.Fecha);
        Assert.IsNull(ticketResponse.Evento);
        Assert.IsInstanceOfType<TicketResponse>(ticketResponse);
    }

    [TestMethod]
    public void Constructor_CuandoTicketTieneEventoTematico_CreaTicketResponseConEvento()
    {
        var tipo = "Evento Especial";
        DateTime fecha = DateTime.Now;
        var eventoTematico = new EventoTematico("Halloween", DateTime.Now, 100, 50);
        var ticket = new Ticket(tipo, fecha, eventoTematico);

        var ticketResponse = new TicketResponse(ticket);

        Assert.AreEqual(tipo, ticketResponse.Tipo);
        Assert.AreEqual(fecha, ticketResponse.Fecha);
        Assert.IsNotNull(ticketResponse.Evento);
        Assert.IsInstanceOfType<EventosTematicosResponse>(ticketResponse.Evento);
    }
}
