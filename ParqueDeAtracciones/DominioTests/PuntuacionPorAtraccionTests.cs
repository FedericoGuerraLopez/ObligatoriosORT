namespace DominioTests;

[TestClass]
public class PuntuacionPorAtraccionTests
{
    [TestMethod]
    public void Ctor_Default_NoLanzaExcepcion_Y_SeteaNombre()
    {
        var estr = new PuntuacionPorAtraccion();

        Assert.IsNotNull(estr);
        Assert.AreEqual("PorAtraccion", estr.Nombre);
    }
}
