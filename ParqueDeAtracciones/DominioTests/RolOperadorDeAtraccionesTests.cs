using Dominio;

namespace DominioTests;

[TestClass]
public class RolOperadorDeAtraccionesTests
{
    [TestMethod]
    public void ConstructorVacio_CreaOperadorDeAtraccionesCorrectamente()
    {
        var operador = new RolOperadorDeAtracciones();
        Assert.IsInstanceOfType(operador, typeof(RolOperadorDeAtracciones));
    }
}
