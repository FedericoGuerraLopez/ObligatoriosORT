using Dominio;

namespace ModelTests.ResponseTests;

[TestClass]
public class UsuarioResponseTest
{
    [TestMethod]
    public void ConstructorNoVacio_CreaUsuarioResponseCorrectamente()
    {
        var nombre = "Diego";
        var apellido = "Herazo";
        var email = "diegoherazo76@gmail.com";
        var contrasena = "Contrasena123";
        var usuario = new Usuario(nombre, apellido, email, contrasena);
        var usuarioResponse = new UsuarioResponse(usuario);
    }
}
