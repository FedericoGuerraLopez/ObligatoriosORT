using Dominio;

namespace DominioTests;

[TestClass]
public class TicketTests
{
    [TestMethod]
    public void NuevoTicket_CuandoConstructorNoEsNulo_EntoncesEsCreado()
    {
        var ticket = new Ticket();
        Assert.IsNotNull(ticket);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevoTicket_CuandoTipoEsNull_EntonceslanzaExcepcion()
    {
        var ticket = new Ticket();
        ticket.Tipo = null!;
    }

    [TestMethod]
    public void NuevoTicket_CuandoTipoEsGeneral_EntoncesAsignarCorrectamente()
    {
        var ticket = new Ticket();
        var tipoEsperado = "General";
        ticket.Tipo = "General";
        Assert.AreEqual(tipoEsperado, ticket.Tipo);
    }

    [TestMethod]
    public void NuevoTicket_CuandoTipoEsEventoEspecial_EntoncesAsignarCorrectamente()
    {
        var tipo = "Evento Especial";
        DateTime fecha = DateTime.Now;
        var eventoTematico = new EventoTematico();
        var ticket = new Ticket(tipo, fecha, eventoTematico);
        Assert.AreEqual(tipo, ticket.Tipo);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevoTicket_CuandoTipoNoEsValido_EntonceslanzaExcepcion()
    {
        var ticket = new Ticket();
        ticket.Tipo = "Libertadores";
    }

    [TestMethod]
    public void NuevoTicket_CuandoAgregoFechaNoNull_EntoncesAsignarCorrectamente()
    {
        var ticket = new Ticket();
        Assert.IsNotNull(ticket.FechaDeVisita);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevoTicket_CuandoAgregoFechaValorDefault_EntoncesLanzoExcepcion()
    {
        var ticket = new Ticket();
        var fecha = default(DateTime);
        ticket.FechaDeVisita = fecha;
    }

    [TestMethod]
    public void NuevoTicket_CuandoSeAsignaId_EntoncesSeAsignaCorrectamente()
    {
        var ticket = new Ticket();
        Assert.AreNotEqual(Guid.Empty, ticket.Id);
    }

    [TestMethod]
    public void NuevoTicket_CuandoTipoEsGeneral_EntoncesEventoTematicoDebeSerNull()
    {
        var ticket = new Ticket();
        ticket.Tipo = "General";
        Assert.IsNull(ticket.EventoTematico);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void NuevoTicket_CuandoTipoEsGeneralYSeAsignaEventoTematico_EntoncesLanzaExcepcion()
    {
        var ticket = new Ticket();
        var eventoTematico = new EventoTematico();
        ticket.Tipo = "General";
        ticket.EventoTematico = eventoTematico;
    }

    [TestMethod]
    public void NuevoTicket_CuandoTipoEsEventoEspecial_EntoncesDebeAceptarEventoTematico()
    {
        var tipo = "Evento Especial";
        DateTime fecha = DateTime.Now;
        var eventoTematico = new EventoTematico();
        var ticket = new Ticket(tipo, fecha, eventoTematico);
        Assert.IsNotNull(ticket.EventoTematico);
        Assert.AreEqual(eventoTematico, ticket.EventoTematico);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void NuevoTicket_CuandoTipoEsEventoEspecialYEventoTematicoEsNull_EntoncesLanzaExcepcion()
    {
        var tipo = "Evento Especial";
        EventoTematico eventoTematico = null!;
        var ticket = new Ticket(tipo, DateTime.Now, eventoTematico);
        Assert.IsNull(ticket.EventoTematico);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void NuevoTicket_CuandoCambioTipoAGeneralYTieneEventoTematico_EntoncesLanzaExcepcion()
    {
        var tipo = "Evento Especial";
        DateTime fecha = DateTime.Now;
        var eventoTematico = new EventoTematico();
        var ticket = new Ticket(tipo, fecha, eventoTematico);
        ticket.Tipo = "General";
    }

    [TestMethod]
    public void NuevoTicket_ConstructorConParametros_EntoncesAsignarCorrectamenteYCreaTicket()
    {
        var tipo = "Evento Especial";
        DateTime fecha = DateTime.Now;
        var eventoTematico = new EventoTematico();
        var ticket = new Ticket(tipo, fecha, eventoTematico);
        Assert.AreEqual(tipo, ticket.Tipo);
        Assert.AreEqual(fecha, ticket.FechaDeVisita);
        Assert.AreEqual(eventoTematico, ticket.EventoTematico);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void NuevoTicket_CuandoCambioAEventoEspecialSinEventoTematico_EntoncesLanzaExcepcion()
    {
        var ticket = new Ticket();
        ticket.Tipo = "Evento Especial";
    }
}
