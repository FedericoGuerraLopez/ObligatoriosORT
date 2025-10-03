using DataAccess;
using DataAccess.Repositorios;
using Dominio;

namespace RepositoriosTest;

[TestClass]
public class RepoTicketTest
{
    private InMemoryContextoSQLFactory? _contextFactory;
    private ContextoSQL? _contexto;
    private RepoTicket? _repoTicket;
    private Ticket? _ticket;
    private Ticket? _ticket2;

    [TestInitialize]
    public void OnTestInitialize()
    {
        _contextFactory = new InMemoryContextoSQLFactory();
        _contexto = _contextFactory.CreateContextoDB();
        _repoTicket = new RepoTicket(_contexto);
        EventoTematico evento = new EventoTematico();
        EventoTematico evento2 = new EventoTematico();
        _ticket = new Ticket("Evento Especial", DateTime.Now, evento);
        _ticket2 = new Ticket("Evento Especial", DateTime.Now.AddDays(1), evento2);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void ObtenerTodosLosTickets_CuandoLLamoAObtenerTickets_EntoncesDevuelveTodosLosTickets()
    {
        _repoTicket?.CrearTicket(_ticket!);
        List<Ticket> tickets = _repoTicket!.ObtenerTickets();
        Assert.AreEqual(tickets.Count, 1);
    }

    [TestMethod]
    public void CrearTicket_CuandoElTicketEsValido_EntoncesSeAgregaCorrectamenteALaDB()
    {
        _repoTicket?.CrearTicket(_ticket!);
        List<Ticket> tickets = _repoTicket!.ObtenerTickets();
        Assert.AreEqual(tickets.Count, 1);
    }

    [TestMethod]
    public void ObtenerTickets_CuandoNoHayTickets_EntoncesDevuelveListaEsVacia()
    {
        List<Ticket> tickets = _repoTicket!.ObtenerTickets();
        Assert.IsNotNull(tickets);
        Assert.AreEqual(tickets.Count, 0);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ObtenerTicket_CuandoNoExisteTicketConEseQr_LanzaExcepcion()
    {
        var idFalsa = Guid.NewGuid();
        _repoTicket?.ObtenerTicketPorQr(idFalsa);
    }

    [TestMethod]
    public void ObtenerAtraccion_CuandoExisteAtraccionConEseID_RetornaLaAtraccionConSusDatosCorrectos()
    {
        _repoTicket?.CrearTicket(_ticket!);
        Ticket? ticket = _repoTicket?.ObtenerTicketPorQr(_ticket!.Id);
        Assert.IsNotNull(ticket);
        Assert.AreEqual(ticket.Id, _ticket!.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void EliminarTicket_CuandoNoExisteTicketConEseQr_TiraExcepcion()
    {
        var idFalsa = Guid.NewGuid();
        _repoTicket?.EliminarTicket(idFalsa);
    }

    [TestMethod]
    public void EliminarTicket_CuandoIdEsValido_EliminaTicket()
    {
       _repoTicket?.CrearTicket(_ticket!);
       _repoTicket?.EliminarTicket(_ticket!.Id);
       List<Ticket>? tickets = _repoTicket?.ObtenerTickets();
       Assert.IsNotNull(tickets);
       Assert.AreEqual(tickets.Count, 0);
    }

    [TestMethod]
    public void ExisteTicket_CuandoTicketExiste_EntoncesRetornaTrue()
    {
        _repoTicket?.CrearTicket(_ticket!);
        var resultado = _repoTicket?.ExisteTicket(_ticket!.Id);
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void ExisteTicket_CuandoTicketNoExiste_EntoncesRetornaFalse()
    {
        var resultado = _repoTicket?.ExisteTicket(_ticket!.Id);
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void ModificarTicket_CuandoTicketExiste_EntoncesModificaCorrectamente()
    {
        _repoTicket?.CrearTicket(_ticket!);
        _repoTicket?.ModificarTicket(_ticket!.Id, _ticket2!);
        Ticket? ticket = _repoTicket?.ObtenerTicketPorQr(_ticket!.Id);
        Assert.AreEqual(ticket!.FechaDeVisita, _ticket2!.FechaDeVisita);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ModificarTicket_CuandoTicketNoExiste_EntoncesLanzaExcepcion()
    {
        _repoTicket?.ModificarTicket(_ticket!.Id, _ticket2!);
    }

    [TestMethod]
    public void ModificarTicket_CuandoCambioConEventoTematico_EntoncesModificaConEvento()
    {
        _repoTicket?.CrearTicket(_ticket!);
        _repoTicket?.ModificarTicket(_ticket!.Id, _ticket2!);
        Assert.AreEqual(_ticket!.EventoTematico!.Id, _ticket2!.EventoTematico!.Id);
    }
}
