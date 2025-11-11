using Dominio;
using EstrategiaPorAtraccion;
using Modelos.Request;

namespace ModelTests.RequestTests;

[TestClass]
public class EstrategiaPuntuacionRequestTest
{
    private EstrategiaPuntuacionRequest _requestTest = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _requestTest = new EstrategiaPuntuacionRequest();
    }

    [TestMethod]
    public void ToEntity_ConTipoPorAtraccion_RetornaPuntuacionPorAtraccion()
    {
        _requestTest.TipoEstrategia = "PorAtraccion";

        EstrategiaPuntuacion estrategia = _requestTest.ToEntity();

        Assert.IsNotNull(estrategia);
        Assert.IsInstanceOfType(estrategia, typeof(PuntuacionPorAtraccion));
        Assert.AreEqual("PorAtraccion", estrategia.Nombre);
    }

    [TestMethod]
    public void ToEntity_ConTipoPorEventoSinParametros_RetornaPuntuacionPorEventoConValoresPorDefecto()
    {
        _requestTest.TipoEstrategia = "PorEvento";

        EstrategiaPuntuacion estrategia = _requestTest.ToEntity();

        Assert.IsNotNull(estrategia);
        Assert.IsInstanceOfType(estrategia, typeof(PuntuacionPorEvento));
        var evento = (PuntuacionPorEvento)estrategia;
        Assert.AreEqual(50, evento.PuntosBase);
        Assert.AreEqual(2.0, evento.Multiplicador);
    }

    [TestMethod]
    public void ToEntity_ConTipoPorEventoConParametros_RetornaPuntuacionPorEventoConValoresPersonalizados()
    {
        _requestTest.TipoEstrategia = "PorEvento";
        _requestTest.PuntosBase = 30;
        _requestTest.Multiplicador = 4.0;

        EstrategiaPuntuacion estrategia = _requestTest.ToEntity();

        Assert.IsNotNull(estrategia);
        Assert.IsInstanceOfType(estrategia, typeof(PuntuacionPorEvento));
        var evento = (PuntuacionPorEvento)estrategia;
        Assert.AreEqual(30, evento.PuntosBase);
        Assert.AreEqual(4.0, evento.Multiplicador);
    }

    [TestMethod]
    public void ToEntity_ConTipoPorEventoSoloPuntosBase_RetornaPuntuacionPorEventoConValoresPorDefecto()
    {
        _requestTest.TipoEstrategia = "PorEvento";
        _requestTest.PuntosBase = 30;

        EstrategiaPuntuacion estrategia = _requestTest.ToEntity();

        Assert.IsNotNull(estrategia);
        Assert.IsInstanceOfType(estrategia, typeof(PuntuacionPorEvento));
        var evento = (PuntuacionPorEvento)estrategia;
        Assert.AreEqual(50, evento.PuntosBase);
        Assert.AreEqual(2.0, evento.Multiplicador);
    }

    [TestMethod]
    public void ToEntity_ConTipoPorEventoSoloMultiplicador_RetornaPuntuacionPorEventoConValoresPorDefecto()
    {
        _requestTest.TipoEstrategia = "PorEvento";
        _requestTest.Multiplicador = 4.0;

        EstrategiaPuntuacion estrategia = _requestTest.ToEntity();

        Assert.IsNotNull(estrategia);
        Assert.IsInstanceOfType(estrategia, typeof(PuntuacionPorEvento));
        var evento = (PuntuacionPorEvento)estrategia;
        Assert.AreEqual(50, evento.PuntosBase);
        Assert.AreEqual(2.0, evento.Multiplicador);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ToEntity_ConTipoPorCombo_LanzaInvalidOperationException()
    {
        _requestTest.TipoEstrategia = "PorCombo";
        _requestTest.AtraccionesIds = [Guid.NewGuid(), Guid.NewGuid()];
        _requestTest.PuntosBonificacion = 150;
        _requestTest.VentanaMinutos = 20;

        _requestTest.ToEntity();
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ToEntity_ConTipoEstrategiaInvalido_LanzaArgumentException()
    {
        _requestTest.TipoEstrategia = "TipoInvalido >:(";

        _requestTest.ToEntity();
    }
}
