using Dominio;
using Modelos.Request;

namespace ModelTests.RequestTests;

[TestClass]
public class TicketRequestTest
{
    [TestMethod]
    public void ConstructorConParametros_CuandoSeInstancia_EntoncesAsignaCorrectamente()
    {
        var tipo = "General";
        DateTime fecha = DateTime.Now;
        Guid? eventoId = null;

        var ticketRequest = new TicketRequest(tipo, fecha, eventoId);

        Assert.IsNotNull(ticketRequest);
        Assert.AreEqual(tipo, ticketRequest.Tipo);
        Assert.AreEqual(fecha, ticketRequest.FechaVisita);
        Assert.IsNull(ticketRequest.EventoTematicoId);
    }

    [TestMethod]
    public void ConstructorConParametros_CuandoTieneEventoId_EntoncesAsignaCorrectamente()
    {
        var tipo = "Evento Especial";
        DateTime fecha = DateTime.Now;
        var eventoId = Guid.NewGuid();

        var ticketRequest = new TicketRequest(tipo, fecha, eventoId);

        Assert.IsNotNull(ticketRequest);
        Assert.AreEqual(tipo, ticketRequest.Tipo);
        Assert.AreEqual(fecha, ticketRequest.FechaVisita);
        Assert.AreEqual(eventoId, ticketRequest.EventoTematicoId);
    }

    [TestMethod]
    public void PropiedadTipo_CuandoSeModifica_EntoncesActualizaCorrectamente()
    {
        var ticketRequest = new TicketRequest("General", DateTime.Now, null);
        var nuevoTipo = "Evento Especial";

        ticketRequest.Tipo = nuevoTipo;

        Assert.AreEqual(nuevoTipo, ticketRequest.Tipo);
    }

    [TestMethod]
    public void PropiedadFechaVisita_CuandoSeModifica_EntoncesActualizaCorrectamente()
    {
        var ticketRequest = new TicketRequest("General", DateTime.Now, null);
        DateTime nuevaFecha = DateTime.Now.AddDays(5);

        ticketRequest.FechaVisita = nuevaFecha;

        Assert.AreEqual(nuevaFecha, ticketRequest.FechaVisita);
    }

    [TestMethod]
    public void PropiedadEventoTematicoId_CuandoSeModifica_EntoncesActualizaCorrectamente()
    {
        var ticketRequest = new TicketRequest("General", DateTime.Now, null);
        var eventoId = Guid.NewGuid();

        ticketRequest.EventoTematicoId = eventoId;

        Assert.AreEqual(eventoId, ticketRequest.EventoTematicoId);
    }

    [TestMethod]
    public void ToEntity_CuandoEsTicketGeneral_EntoncesRetornaTicketSinEvento()
    {
        var tipo = "General";
        DateTime fecha = DateTime.Now;
        var ticketRequest = new TicketRequest(tipo, fecha, null);

        Ticket ticketDominio = ticketRequest.ToEntity();

        Assert.IsNotNull(ticketDominio);
        Assert.IsInstanceOfType(ticketDominio, typeof(Ticket));
        Assert.AreEqual(tipo, ticketDominio.TipoEntrada);
        Assert.AreEqual(fecha, ticketDominio.FechaDeVisita);
        Assert.IsNull(ticketDominio.EventoTematico);
    }

    [TestMethod]
    public void ToEntity_CuandoEsTicketEventoEspecial_EntoncesRetornaTicketSinEvento()
    {
        var tipo = "Evento Especial";
        DateTime fecha = DateTime.Now;
        var eventoId = Guid.NewGuid();
        var ticketRequest = new TicketRequest(tipo, fecha, eventoId);

        Ticket ticketDominio = ticketRequest.ToEntity();

        Assert.IsNotNull(ticketDominio);
        Assert.IsInstanceOfType(ticketDominio, typeof(Ticket));
        Assert.AreEqual(tipo, ticketDominio.TipoEntrada);
        Assert.AreEqual(fecha, ticketDominio.FechaDeVisita);
        Assert.IsNull(ticketDominio.EventoTematico);
    }

    [TestMethod]
    public void ToEntity_CuandoTipoEsGeneral_EntoncesGeneraGuidNuevo()
    {
        var ticketRequest1 = new TicketRequest("General", DateTime.Now, null);
        var ticketRequest2 = new TicketRequest("General", DateTime.Now, null);

        Ticket ticket1 = ticketRequest1.ToEntity();
        Ticket ticket2 = ticketRequest2.ToEntity();

        Assert.AreNotEqual(ticket1.CodigoQR, ticket2.CodigoQR);
        Assert.AreNotEqual(Guid.Empty, ticket1.CodigoQR);
        Assert.AreNotEqual(Guid.Empty, ticket2.CodigoQR);
    }

    [TestMethod]
    public void ToEntity_CuandoSeInvocaMultiplesVeces_EntoncesGeneraDiferentesTickets()
    {
        var ticketRequest = new TicketRequest("General", DateTime.Now, null);

        Ticket ticket1 = ticketRequest.ToEntity();
        Ticket ticket2 = ticketRequest.ToEntity();

        Assert.AreNotEqual(ticket1.CodigoQR, ticket2.CodigoQR);
        Assert.AreNotSame(ticket1, ticket2);
    }

    [TestMethod]
    public void TicketRequest_CuandoEventoIdEsNull_EntoncesEventoTematicoIdEsNull()
    {
        var ticketRequest = new TicketRequest("General", DateTime.Now, null);

        Assert.IsNull(ticketRequest.EventoTematicoId);
    }

    [TestMethod]
    public void TicketRequest_CuandoEventoIdNoEsNull_EntoncesEventoTematicoIdTieneValor()
    {
        var eventoId = Guid.NewGuid();

        var ticketRequest = new TicketRequest("Evento Especial", DateTime.Now, eventoId);

        Assert.IsNotNull(ticketRequest.EventoTematicoId);
        Assert.IsTrue(ticketRequest.EventoTematicoId.HasValue);
        Assert.AreEqual(eventoId, ticketRequest.EventoTematicoId.Value);
    }
}
