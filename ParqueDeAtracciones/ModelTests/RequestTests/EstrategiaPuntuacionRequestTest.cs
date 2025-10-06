using Dominio;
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
}
