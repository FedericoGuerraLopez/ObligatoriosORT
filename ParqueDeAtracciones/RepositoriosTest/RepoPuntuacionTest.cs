using DataAccess;
using DataAccess.Repositorios;

namespace RepositoriosTest;

[TestClass]
public class RepoPuntuacionTest
{
    private InMemoryContextoSQLFactory? _contextFactory;
    private ContextoSQL? _contexto;
    private RepoPuntuacion? _repoPuntuacion;

    [TestInitialize]
    public void Inicializar()
    {
        _contextFactory = new InMemoryContextoSQLFactory();
        _contexto = _contextFactory.CreateContextoDB();
        _repoPuntuacion = new RepoPuntuacion();
    }

    [TestCleanup]
    public void Limpieza()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_CuandoNoHayEstrategiaActiva_RetornaNull()
    {
        var respuesta = _repoPuntuacion!.ObtenerEstrategiaActiva();
        Assert.IsNull(respuesta);
    }
}
