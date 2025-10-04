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
        var respuesta = _repoPuntuacion!.ObtenerEstrategiaActiva();
        Assert.IsNull(respuesta);
    }

    [TestMethod]
    public void ObtenerEstrategiaACtiva_CuandoHayEstrategiaActiva_RetornaLaEstrategia()
    {
        var estrategia = new PuntuacionPorAtraccion();
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia);

        var result = _repoPuntuacion!.ObtenerEstrategiaActiva();

        Assert.IsNotNull(result);
        Assert.AreEqual(result, estrategia);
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

        var result = _repoPuntuacion!.ObtenerEstrategiaActiva();

        Assert.IsNotNull(result);
        Assert.AreEqual(result, estrategia4);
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
        Assert.AreEqual(estrategia, _repoPuntuacion.ObtenerEstrategiaActiva());
    }
}
