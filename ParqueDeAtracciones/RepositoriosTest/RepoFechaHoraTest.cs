using DataAccess;
using DataAccess.Repositorios;
using DataAccess.Repositorios.Interfaces;

namespace RepositoriosTest;
[TestClass]
public class RepoFechaHoraTest
{
    private ContextoSQL? _contexto;
    private IRepoFechaHora? _repo;
    private InMemoryContextoSQLFactory? _contextFactory;

    [TestInitialize]
    public void Inicializar()
    {
        _contextFactory = new InMemoryContextoSQLFactory();
        _contexto = _contextFactory.CreateContextoDB();
        _repo = new RepoFechaHora(_contexto);
    }

    [TestCleanup]
    public void Limpieza()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void ObtenerConfigurada_CuandoNoHayFila_EntoncesRetornaNull()
    {
        var valor = _repo!.ObtenerFechaHoraConfigurada();

        Assert.IsNull(valor);
        Assert.AreEqual(0, _contexto!.FechasHoraConfiguradas.Count());
    }

    [TestMethod]
    public void ObtenerConfigurada_CuandoExisteFila_EntoncesRetornaFechaGuardada()
    {
        var guardada = new DateTime(2025, 10, 1, 9, 30, 0);
        _repo!.EstablecerConfigurada(guardada);

        var valor = _repo!.ObtenerFechaHoraConfigurada();

        Assert.IsNotNull(valor);
        Assert.AreEqual(guardada, valor!.Value);
    }
}
