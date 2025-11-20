using Modelos.Request;

namespace ModelTests.RequestTests;

[TestClass]
public class RolRequestTest
{
    [TestMethod]
    public void NuevoRol_CuandoContructorNoEsVacio_EntoncesCreaRolRequestCorrectamente()
    {
        var nombre = "Visitante";
        var fechaNacimiento = new DateTime(2004, 5, 28);
        var nivelMembresia = "Estandar";

        var rolRequest = new RolRequest(nombre, fechaNacimiento, nivelMembresia);

        Assert.AreEqual(nombre, rolRequest.Nombre);
        Assert.AreEqual(fechaNacimiento, rolRequest.Fecha);
        Assert.AreEqual(nivelMembresia, rolRequest.NivelMembresia);
        Assert.IsInstanceOfType<RolRequest>(rolRequest);
    }
}
