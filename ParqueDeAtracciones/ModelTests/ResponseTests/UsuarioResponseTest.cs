using Dominio;
using Modelos.Response;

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
        var fechaNacimiento = new DateTime(2020, 12, 12);
        var membresia = "VIP";
        var rol = new RolVisitante(fechaNacimiento, membresia);
        var usuario = new Usuario(nombre, apellido, email, contrasena);
        usuario.AgregarRol(rol);
        var usuarioResponse = new UsuarioResponse(usuario);
        Assert.AreEqual(nombre, usuarioResponse.Nombre);
        Assert.AreEqual(apellido, usuarioResponse.Apellido);
        Assert.AreEqual(email, usuarioResponse.Email);
        Assert.AreEqual(rol.NivelMembresia, usuarioResponse.Roles[0].Membresia);
        Assert.AreEqual(rol.FechaNacimiento, usuarioResponse.Roles[0].FechaNacimiento);
        Assert.AreEqual(rol.Nombre, usuarioResponse.Roles[0].Nombre);
    }
}
