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
}
