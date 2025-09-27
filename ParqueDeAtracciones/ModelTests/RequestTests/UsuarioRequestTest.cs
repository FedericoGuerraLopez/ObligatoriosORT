using Modelos.Request;

namespace ModelTests.RequestTests;

[TestClass]
public class UsuarioRequestTest
{
    [TestMethod]
    public void NuevoUsuarioRequest_CuandoContructorNoEsEsVacio_EntoncesCreaUsuarioRequestCorrectamente()
    {
        var nombre = "Diego";
        var apellido = "Herazo";
        var email = "DiegoHerazo76@gmail.com";
        var contrasena = "CafeCafe76";
        var rolRequests = new List<RolRequest>();
        var rolRequest = new RolRequest("RolAdministrador", null, null);
        rolRequests.Add(rolRequest);
        var usuario = new UsuarioRequest(nombre, apellido, email, contrasena, rolRequests);
        Assert.IsNotNull(usuario);
        Assert.IsInstanceOfType<UsuarioRequest>(usuario);
    }

    [TestMethod]
    public void UsuarioRequest_CuandoLLamoAToEntity_EntoncesConvierteAUsuario()
    {
        throw new NotImplementedException();
    }
}
