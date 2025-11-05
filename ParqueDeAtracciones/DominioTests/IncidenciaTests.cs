using Dominio;
namespace DominioTests;

[TestClass]
public class IncidenciaTests
{
    [TestMethod]
    public void NuevaIncidencia_CuandoConstructorNoEsNulo_EntoncesEsCreado()
    {
        var incidencia = new Incidencia();
        Assert.IsNotNull(incidencia);
    }
}
