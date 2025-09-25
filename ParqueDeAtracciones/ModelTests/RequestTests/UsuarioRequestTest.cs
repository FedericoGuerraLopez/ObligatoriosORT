using Modelos.Request;

namespace ModelTests.RequestTests;

[TestClass]
public class UsuarioRequestTest
{
    [TestMethod]
    public void NuevoUsuarioRequest_CuandoContructorNoEsEsVacio_EntoncesCreaUsuarioRequestCorrectamente()
    {
        var nombre = "Diego";
        var usuario = new UsuarioRequest(nombre);
        Assert.IsNotNull(usuario);
        Assert.IsInstanceOfType<UsuarioRequest>(usuario);
    }
}
