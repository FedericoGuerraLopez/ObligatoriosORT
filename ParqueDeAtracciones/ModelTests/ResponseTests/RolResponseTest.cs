using Dominio;
using Modelos.Response;

namespace ModelTests.ResponseTests;

[TestClass]
public class RolResponseTest
{
    [TestMethod]
    public void NuevoRolResponse_CuandoContructorNoEsVacio_EntoncesCreaRolResponseCorrectamente()
    {
        var fecha = new DateTime(2021, 12, 01);
        var nivelMembresia = "VIP";
        var rol = new RolVisitante(fecha, nivelMembresia);

        var rolResponse = new RolResponse(rol);

        Assert.AreEqual(rol.Nombre, rolResponse.Nombre);
        Assert.AreEqual(rolResponse.FechaNacimiento, fecha);
        Assert.AreEqual(rolResponse.Membresia, nivelMembresia);
        Assert.IsNotNull(rolResponse.Visita);
    }
}
