using DataAccess;
using DataAccess.Repositorios;
using Dominio;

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
        _repoPuntuacion = new RepoPuntuacion(_contexto);
    }

    [TestCleanup]
    public void Limpieza()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_CuandoNoHayEstrategiaActiva_RetornaNull()
    {
        EstrategiaPuntuacion? respuesta = _repoPuntuacion!.ObtenerEstrategiaActiva();
        Assert.IsNull(respuesta);
    }

    [TestMethod]
    public void ObtenerEstrategiaACtiva_CuandoHayEstrategiaActiva_RetornaLaEstrategia()
    {
        var estrategia = new PuntuacionPorAtraccion();
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia);

        EstrategiaPuntuacion? result = _repoPuntuacion!.ObtenerEstrategiaActiva();

        Assert.IsNotNull(result);
        Assert.AreEqual(estrategia.Id, result.Id);
        Assert.IsInstanceOfType(result, typeof(PuntuacionPorAtraccion));
    }

    [TestMethod]
    public void ObtenerEstrategiaACtiva_CuandoSeCambioMuchasVEcesLaEstrategia_RetornaLaEstrategiaCorrecta()
    {
        var estrategia = new PuntuacionPorAtraccion();
        var estrategia2 = new PuntuacionPorEvento();
        var estrategia3 = new PuntuacionPorAtraccion();
        var estrategia4 = new PuntuacionPorEvento(30, 4.0);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia2);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia3);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia4);

        EstrategiaPuntuacion? result = _repoPuntuacion!.ObtenerEstrategiaActiva();

        Assert.IsNotNull(result);
        Assert.AreEqual(estrategia4.Id, result.Id);
        Assert.IsInstanceOfType(result, typeof(PuntuacionPorEvento));
        var ev = (PuntuacionPorEvento)result;
        Assert.AreEqual(30, ev.PuntosBase);
        Assert.AreEqual(4.0, ev.Multiplicador);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CambiarEstrategiaActiva_SiEstrategiaEsNull_TiraExcepticon()
    {
        _repoPuntuacion!.CambiarEstrategiaActiva(null!);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_SiEstrategiaEsValida_CambiaEstrategia()
    {
        var estrategia = new PuntuacionPorAtraccion();
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia);
        EstrategiaPuntuacion? result = _repoPuntuacion.ObtenerEstrategiaActiva();
        Assert.IsNotNull(result);
        Assert.AreEqual(estrategia.Id, result.Id);
        Assert.IsInstanceOfType(result, typeof(PuntuacionPorAtraccion));
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_SoloPuedeHaberComoMaximoUnaEstrategiaActiva()
    {
        var estrategia1 = new PuntuacionPorAtraccion();
        var estrategia2 = new PuntuacionPorEvento();
        var estrategia3 = new PuntuacionPorAtraccion();
        var estrategia4 = new PuntuacionPorEvento(30, 4.0);

        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia1);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia2);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia3);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia4);

        EstrategiaPuntuacion? result = _repoPuntuacion!.ObtenerEstrategiaActiva();

        var total = _contexto!.EstrategiaActiva.Count();
        Assert.AreEqual(1, total);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result, typeof(PuntuacionPorEvento));
        var ev = (PuntuacionPorEvento)result;
        Assert.AreEqual(30, ev.PuntosBase);
        Assert.AreEqual(4.0, ev.Multiplicador);
    }
}
