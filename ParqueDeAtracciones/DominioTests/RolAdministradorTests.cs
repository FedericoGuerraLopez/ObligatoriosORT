using Dominio;

namespace DominioTests;

[TestClass]
public class RolAdministradorTests
{
    [TestMethod]
    public void ConstructorVacio_CreaAdministradorCorrectamente()
    {
        var admin = new RolAdministrador();
        Assert.IsInstanceOfType(admin, typeof(RolAdministrador));
    }
}
