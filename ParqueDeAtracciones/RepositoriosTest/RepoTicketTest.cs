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

    [TestInitialize]
    public void OnTestInitialize()
    {
        _contextFactory = new InMemoryContextoSQLFactory();
        _contexto = _contextFactory.CreateContextoDB();
        _repoTicket = new RepoTicket(_contexto);
        var evento = new EventoTematico();
        _ticket = new Ticket("Evento Especial", DateTime.Now, evento);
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
        Ticket? ticket = _repoTicket?.ObtenerTicketPorQr(_ticket!.CodigoQR);
        Assert.IsNotNull(ticket);
        Assert.AreEqual(ticket.CodigoQR, _ticket!.CodigoQR);
    }

    [TestMethod]
    public void ExisteTicket_CuandoTicketExiste_EntoncesRetornaTrue()
    {
        _repoTicket?.CrearTicket(_ticket!);
        var resultado = _repoTicket?.ExisteTicket(_ticket!.CodigoQR);
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void ExisteTicket_CuandoTicketNoExiste_EntoncesRetornaFalse()
    {
        var resultado = _repoTicket?.ExisteTicket(_ticket!.CodigoQR);
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    [ExpectedException(typeof(Microsoft.EntityFrameworkCore.DbUpdateException))]
    public void CrearTicket_CuandoYaExisteMismoId_EntoncesLanzaDbUpdateException()
    {
        _repoTicket!.CrearTicket(_ticket!);
        _repoTicket!.CrearTicket(_ticket!);
    }
}
