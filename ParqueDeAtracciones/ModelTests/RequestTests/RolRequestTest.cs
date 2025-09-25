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
    }
}
