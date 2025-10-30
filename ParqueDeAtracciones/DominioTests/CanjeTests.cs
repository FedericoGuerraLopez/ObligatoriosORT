using Dominio;

namespace DominioTests;

[TestClass]
public class CanjeTests
{
    [TestMethod]
    public void NuevoCanje_CuandoConstructorVacio_EntoncesSeCrea()
    {
        var canje = new Canje();
        Assert.IsNotNull(canje);
    }

    [TestMethod]
    public void NuevoCanje_CuandoSeGeneraId_EntoncesNoEsVacio()
    {
        var canje = new Canje();
        Assert.AreNotEqual(Guid.Empty, canje.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Canje_CuandoUsuarioIdEsVacio_EntoncesLanzaExcepcion()
    {
        var canje = new Canje();
        canje.UsuarioId = Guid.Empty;
    }

    [TestMethod]
    public void Canje_CuandoUsuarioIdEsValido_EntoncesAsignaCorrectamente()
    {
        var canje = new Canje();
        var usuarioId = Guid.NewGuid();
        canje.UsuarioId = usuarioId;
        Assert.AreEqual(usuarioId, canje.UsuarioId);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Canje_CuandoRecompensaIdEsVacio_EntoncesLanzaExcepcion()
    {
        var canje = new Canje();
        canje.RecompensaId = Guid.Empty;
    }

    [TestMethod]
    public void Canje_CuandoRecompensaIdEsValido_EntoncesAsignaCorrectamente()
    {
        var canje = new Canje();
        var recompensaId = Guid.NewGuid();
        canje.RecompensaId = recompensaId;
        Assert.AreEqual(recompensaId, canje.RecompensaId);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Canje_CuandoPuntosDebitadosEsMenorOIgualACero_EntoncesLanzaExcepcion()
    {
        var canje = new Canje();
        canje.PuntosDebitados = 0;
    }

    [TestMethod]
    public void Canje_CuandoPuntosDebitadosEsValido_EntoncesAsignaCorrectamente()
    {
        var canje = new Canje();
        canje.PuntosDebitados = 150;
        Assert.AreEqual(150, canje.PuntosDebitados);
    }

    [TestMethod]
    public void Canje_CuandoFechaEsAsignada_EntoncesSeAsignaCorrectamente()
    {
        var canje = new Canje();
        var fecha = new DateTime(2025, 10, 28, 12, 0, 0);
        canje.Fecha = fecha;
        Assert.AreEqual(fecha, canje.Fecha);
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
