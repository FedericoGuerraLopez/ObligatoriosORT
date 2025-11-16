using Dominio;

namespace DominioTests;

[TestClass]
public class CanjeTests
{
    private Canje _canjeGenerico = null!;

    [TestInitialize]
    public void OnInitialize()
    {
        _canjeGenerico = new Canje();
    }

    [TestMethod]
    public void NuevoCanje_CuandoConstructorVacio_EntoncesSeCrea()
    {
        Assert.IsNotNull(_canjeGenerico);
    }

    [TestMethod]
    public void NuevoCanje_CuandoSeGeneraId_EntoncesNoEsVacio()
    {
        Assert.AreNotEqual(Guid.Empty, _canjeGenerico.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Canje_CuandoUsuarioIdEsVacio_EntoncesLanzaExcepcion()
    {
        _canjeGenerico.UsuarioId = Guid.Empty;
    }

    [TestMethod]
    public void Canje_CuandoUsuarioIdEsValido_EntoncesAsignaCorrectamente()
    {
        var usuarioId = Guid.NewGuid();

        _canjeGenerico.UsuarioId = usuarioId;

        Assert.AreEqual(usuarioId, _canjeGenerico.UsuarioId);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Canje_CuandoRecompensaIdEsVacio_EntoncesLanzaExcepcion()
    {
        _canjeGenerico.RecompensaId = Guid.Empty;
    }

    [TestMethod]
    public void Canje_CuandoRecompensaIdEsValido_EntoncesAsignaCorrectamente()
    {
        var recompensaId = Guid.NewGuid();

        _canjeGenerico.RecompensaId = recompensaId;

        Assert.AreEqual(recompensaId, _canjeGenerico.RecompensaId);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Canje_CuandoPuntosDebitadosEsMenorOIgualACero_EntoncesLanzaExcepcion()
    {
        _canjeGenerico.PuntosDebitados = 0;
    }

    [TestMethod]
    public void Canje_CuandoPuntosDebitadosEsValido_EntoncesAsignaCorrectamente()
    {
        _canjeGenerico.PuntosDebitados = 150;

        Assert.AreEqual(150, _canjeGenerico.PuntosDebitados);
    }

    [TestMethod]
    public void Canje_CuandoFechaEsAsignada_EntoncesSeAsignaCorrectamente()
    {
        var fecha = new DateTime(2025, 10, 28, 12, 0, 0);

        _canjeGenerico.Fecha = fecha;

        Assert.AreEqual(fecha, _canjeGenerico.Fecha);
    }

    [TestMethod]
    public void Canje_CuandoConstructorConParametros_EntoncesAsignaCorrectamente()
    {
        var usuarioId = Guid.NewGuid();
        var recompensaId = Guid.NewGuid();
        var fecha = new DateTime(2025, 10, 28, 13, 30, 0);
        var puntos = 100;

        var canje = new Canje(usuarioId, recompensaId, fecha, puntos);

        Assert.AreNotEqual(Guid.Empty, canje.Id);
        Assert.AreEqual(usuarioId, canje.UsuarioId);
        Assert.AreEqual(recompensaId, canje.RecompensaId);
        Assert.AreEqual(fecha, canje.Fecha);
        Assert.AreEqual(puntos, canje.PuntosDebitados);
    }
}
