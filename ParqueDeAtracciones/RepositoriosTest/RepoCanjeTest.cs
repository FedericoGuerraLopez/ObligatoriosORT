using DataAccess;
using DataAccess.Repositorios;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace RepositoriosTest;

[TestClass]
public class RepoCanjeTest
{
    private InMemoryContextoSQLFactory? _factory;
    private ContextoSQL? _context;
    private RepoCanje? _repo;

    [TestInitialize]
    public void Inicializar()
    {
        _factory = new InMemoryContextoSQLFactory();
        _context = _factory.CreateContextoDB();
        _repo = new RepoCanje(_context);
    }

    [TestCleanup]
    public void Limpiar()
    {
        _context?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AgregarCanje_CuandoEsValido_PersisteCorrectamente()
    {
        var canje = new Canje
        {
            Id = Guid.NewGuid(),
            UsuarioId = Guid.NewGuid(),
            RecompensaId = Guid.NewGuid(),
            Fecha = new DateTime(2025, 10, 28, 14, 0, 0),
            PuntosDebitados = 50
        };

        _repo!.AgregarCanje(canje);

        var enDb = _context!.Canjes.FirstOrDefault(c => c.Id == canje.Id);

        Assert.IsNotNull(enDb);
        Assert.AreEqual(canje.UsuarioId, enDb!.UsuarioId);
        Assert.AreEqual(canje.RecompensaId, enDb.RecompensaId);
        Assert.AreEqual(canje.Fecha, enDb.Fecha);
        Assert.AreEqual(canje.PuntosDebitados, enDb.PuntosDebitados);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void AgregarCanje_CuandoEsNull_TiraArgumentNullException()
    {
        _repo!.AgregarCanje(null!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AgregarCanje_CuandoYaExisteMismoId_TiraArgumentException()
    {
        var canje = new Canje
        {
            Id = Guid.NewGuid(),
            UsuarioId = Guid.NewGuid(),
            RecompensaId = Guid.NewGuid(),
            Fecha = new DateTime(2025, 10, 28, 14, 0, 0),
            PuntosDebitados = 100
        };

        _repo!.AgregarCanje(canje);
        _repo!.AgregarCanje(canje);
    }
}
