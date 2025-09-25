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
        var usuario = new UsuarioRequest(nombre, apellido, email, contrasena);
        Assert.IsNotNull(usuario);
        Assert.IsInstanceOfType<UsuarioRequest>(usuario);
    }
}
