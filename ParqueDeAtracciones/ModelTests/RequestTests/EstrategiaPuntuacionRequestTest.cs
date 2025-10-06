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
}
