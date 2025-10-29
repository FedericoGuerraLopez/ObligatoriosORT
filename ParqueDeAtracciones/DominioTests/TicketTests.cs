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
        ticket.TipoEntrada = null!;
    }

    [TestMethod]
    public void NuevoTicket_CuandoTipoEsGeneral_EntoncesAsignarCorrectamente()
    {
        var ticket = new Ticket();
        var tipoEsperado = "General";
        ticket.TipoEntrada = "General";
        Assert.AreEqual(tipoEsperado, ticket.TipoEntrada);
    }

    [TestMethod]
    public void NuevoTicket_CuandoTipoEsEventoEspecial_EntoncesAsignarCorrectamente()
    {
        var tipo = "Evento Especial";
        DateTime fecha = DateTime.Now;
        var eventoTematico = new EventoTematico();
        var ticket = new Ticket(tipo, fecha, eventoTematico);
        Assert.AreEqual(tipo, ticket.TipoEntrada);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevoTicket_CuandoTipoNoEsValido_EntonceslanzaExcepcion()
    {
        var ticket = new Ticket();
        ticket.TipoEntrada = "Libertadores";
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
        Assert.AreNotEqual(Guid.Empty, ticket.CodigoQR);
    }

    [TestMethod]
    public void NuevoTicket_CuandoTipoEsGeneral_EntoncesEventoTematicoDebeSerNull()
    {
        var ticket = new Ticket();
        ticket.TipoEntrada = "General";
        Assert.IsNull(ticket.EventoTematico);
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
    public void NuevoTicket_ConstructorConParametros_EntoncesAsignarCorrectamenteYCreaTicket()
    {
        var tipo = "Evento Especial";
        DateTime fecha = DateTime.Now;
        var eventoTematico = new EventoTematico();
        var ticket = new Ticket(tipo, fecha, eventoTematico);
        Assert.AreEqual(tipo, ticket.TipoEntrada);
        Assert.AreEqual(fecha, ticket.FechaDeVisita);
        Assert.AreEqual(eventoTematico, ticket.EventoTematico);
    }
}
