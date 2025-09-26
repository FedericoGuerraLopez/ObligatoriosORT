using Dominio;

namespace DominioTests;

[TestClass]
public class RolVisitanteTests
{
    [TestMethod]
    public void ConstructorVacio_CreaVisitanteCorrectamente()
    {
        var visitante = new RolVisitante();
        Assert.IsInstanceOfType(visitante, typeof(RolVisitante));
    }
}
