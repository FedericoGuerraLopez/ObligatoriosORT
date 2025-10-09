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

    [TestMethod]
    public void ConstructorVacio_CreaOperadorDeAtraccionesConLosDatosHeredadosDelRol()
    {
        var operador = new RolOperadorDeAtracciones();
        Assert.AreEqual("RolOperadorDeAtracciones", operador.Nombre);
        Assert.AreNotEqual(Guid.Empty, operador.Id);
    }
}
