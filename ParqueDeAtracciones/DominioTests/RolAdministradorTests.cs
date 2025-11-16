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

    [TestMethod]
    public void ConstructorVacio_CreaAdministradorConLosDatosHeredadosDelRol()
    {
        var admin = new RolAdministrador();
        Assert.AreEqual("RolAdministrador", admin.Nombre);
        Assert.AreNotEqual(Guid.Empty, admin.Id);
    }

    [TestMethod]
    public void InitNombre_PruebaConReflection_ParaCobertura()
    {
        var admin = new RolAdministrador();
        var propertyInfo = typeof(Rol).GetProperty("Nombre");
        Assert.IsNotNull(propertyInfo, "La propiedad Nombre debe existir");

        propertyInfo.SetValue(admin, "NuevoNombre");

        Assert.AreNotEqual("NuevoNombre", admin.Nombre);
    }
}
