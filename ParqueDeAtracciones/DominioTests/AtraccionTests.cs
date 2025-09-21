using Dominio;

namespace DominioTests;

[TestClass]
public class AtraccionTests
{
    [TestMethod]
    public void NuevaAtraccion_CuandoConstructorNoEsNulo_EntoncesEsCreado()
    {
        Atraccion atraccion = new Atraccion();
        Assert.IsNotNull(atraccion);
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoNombreNoEsNulo_EntoncesLanzaExcepcion()
    {
        throw new NotImplementedException();
    }
}
