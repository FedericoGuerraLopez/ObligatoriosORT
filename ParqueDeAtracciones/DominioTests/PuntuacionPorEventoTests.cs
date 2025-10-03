using Dominio;

namespace DominioTests;

[TestClass]
public class PuntuacionPorEventoTests
{
    [TestMethod]
    public void Ctor_CreaPuntuacionPorEventoYSetteaDatos()
    {
        var puntosBase = 50;
        var multiplicador = 2.0;
        var estr = new PuntuacionPorEvento();

        Assert.IsNotNull(estr);
        Assert.AreEqual("PorEvento", estr.Nombre);
        Assert.AreEqual(puntosBase, estr.PuntosBase);
        Assert.AreEqual(multiplicador, estr.Multiplicador);
    }
}
