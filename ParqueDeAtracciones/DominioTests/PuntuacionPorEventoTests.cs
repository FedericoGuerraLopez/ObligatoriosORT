using Dominio;

namespace DominioTests;

[TestClass]
public class PuntuacionPorEventoTests
{
    [TestMethod]
    public void CtorVacio_CreaPuntuacionPorEventoYSetteaDatos()
    {
        var puntosBase = 50;
        var multiplicador = 2.0;
        var estr = new PuntuacionPorEvento();

        Assert.IsNotNull(estr);
        Assert.AreEqual("PorEvento", estr.Nombre);
        Assert.AreEqual(puntosBase, estr.PuntosBase);
        Assert.AreEqual(multiplicador, estr.Multiplicador);
    }

    [TestMethod]
    public void CtorNoVacios_CreaPuntuacionPorEventoYSetteaDatos()
    {
        var puntosBase = 100;
        var multiplicador = 2.5;
        var estr = new PuntuacionPorEvento(puntosBase, multiplicador);

        Assert.IsNotNull(estr);
        Assert.AreEqual("PorEvento", estr.Nombre);
        Assert.AreEqual(puntosBase, estr.PuntosBase);
        Assert.AreEqual(multiplicador, estr.Multiplicador);
    }
}
