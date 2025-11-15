using DataAccess;
using DataAccess.Repositorios;
using DataAccess.Repositorios.Interfaces;

namespace RepositoriosTest;

[TestClass]
public class RepoFechaHoraTest
{
    private InMemoryContextoSQLFactory? _contextFactory;
    private ContextoSQL? _contexto;
    private IRepoFechaHora? _repo;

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
        DateTime? valor = _repo!.ObtenerFechaHoraConfigurada();

        Assert.IsNull(valor);
        Assert.AreEqual(0, _contexto!.FechasHoraConfiguradas.Count());
    }

    [TestMethod]
    public void EstablecerConfigurada_CuandoNoHayFila_EntoncesInsertaFilaUnica()
    {
        var nueva = new DateTime(2025, 9, 2, 14, 45, 0);

        _repo!.EstablecerConfigurada(nueva);

        var filas = _contexto!.FechasHoraConfiguradas.ToList();
        Assert.AreEqual(1, filas.Count);
        Assert.AreEqual(1, filas[0].Id);
        Assert.AreEqual(nueva, filas[0].FechaHora);
        Assert.IsTrue(filas[0].ActualizadoEn > DateTime.UtcNow.AddMinutes(-1));
    }

    [TestMethod]
    public void EstablecerConfigurada_CuandoYaExisteFila_EntoncesActualizaSinDuplicar()
    {
        var inicial = new DateTime(2025, 9, 1, 10, 0, 0);
        _repo!.EstablecerConfigurada(inicial);

        var nueva = new DateTime(2025, 9, 3, 10, 0, 0);
        DateTime actualizadoEnAntes = _contexto!.FechasHoraConfiguradas.First().ActualizadoEn;

        _repo!.EstablecerConfigurada(nueva);

        var filas = _contexto!.FechasHoraConfiguradas.ToList();
        Assert.AreEqual(1, filas.Count);
        Assert.AreEqual(1, filas[0].Id);
        Assert.AreEqual(nueva, filas[0].FechaHora);
        Assert.IsTrue(filas[0].ActualizadoEn > actualizadoEnAntes);
    }

    [TestMethod]
    public void ObtenerConfigurada_CuandoExisteFila_EntoncesRetornaFechaGuardadaMasTiempoTranscurrido()
    {
        var guardada = new DateTime(2025, 10, 1, 9, 30, 0);
        _repo!.EstablecerConfigurada(guardada);
        Thread.Sleep(100);
        DateTime? valor = _repo!.ObtenerFechaHoraConfigurada();
        Assert.IsNotNull(valor);
        Assert.IsTrue(valor!.Value >= guardada);
        Assert.IsTrue(valor.Value < guardada.AddSeconds(1));
    }

    [TestMethod]
    public void EstablecerConfigurada_MultiplesLlamadas_EntoncesMantieneUnaSolaFila()
    {
        _repo!.EstablecerConfigurada(new DateTime(2025, 9, 2, 14, 45, 0));
        _repo!.EstablecerConfigurada(new DateTime(2025, 9, 3, 10, 0, 0));
        _repo!.EstablecerConfigurada(new DateTime(2025, 9, 4, 8, 15, 0));

        var filas = _contexto!.FechasHoraConfiguradas.ToList();
        Assert.AreEqual(1, filas.Count);
        Assert.AreEqual(1, filas[0].Id);
        Assert.AreEqual(new DateTime(2025, 9, 4, 8, 15, 0), filas[0].FechaHora);
    }
}
