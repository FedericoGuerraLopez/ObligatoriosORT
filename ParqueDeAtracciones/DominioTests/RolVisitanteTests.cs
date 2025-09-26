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

    [TestMethod]
    public void ConstructorVacio_CreaVisitanteConLosDatosHeredadosDelRol()
    {
        var operador = new RolOperadorDeAtracciones();
        Assert.AreEqual("RolVisitante", operador.Nombre);
        Assert.AreNotEqual(Guid.Empty, operador.Id);
    }
}
