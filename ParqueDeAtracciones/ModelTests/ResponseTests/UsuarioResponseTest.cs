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
        var contrasena = "Contrasena123.";
        var fechaNacimiento = new DateTime(2020, 12, 12);
        var membresia = "VIP";
        var rol1 = new RolVisitante(fechaNacimiento, membresia);
        var rol2 = new RolAdministrador();
        var rol3 = new RolOperadorDeAtracciones();
        var usuario = new Usuario(nombre, apellido, email, contrasena);
        usuario.AgregarRol(rol1);
        usuario.AgregarRol(rol2);
        usuario.AgregarRol(rol3);
        var usuarioResponse = new UsuarioResponse(usuario);
        Assert.AreEqual(nombre, usuarioResponse.Nombre);
        Assert.AreEqual(apellido, usuarioResponse.Apellido);
        Assert.AreEqual(email, usuarioResponse.Email);
        Assert.AreEqual(rol1.NivelMembresia, usuarioResponse.Roles[0].Membresia);
        Assert.AreEqual(rol1.FechaNacimiento, usuarioResponse.Roles[0].FechaNacimiento);
        Assert.AreEqual(rol1.Nombre, usuarioResponse.Roles[0].Nombre);
        Assert.AreEqual(rol2.Nombre, usuarioResponse.Roles[1].Nombre);
        Assert.AreEqual(rol3.Nombre, usuarioResponse.Roles[2].Nombre);
        Assert.AreEqual(usuarioResponse.Tickets.Count, 0);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConstructorNoVacio_CuandoHayRolIncorrecto_EntoncesLanzaExcepcion()
    {
        var nombre = "Diego";
        var apellido = "Herazo";
        var email = "diegoherazo76@gmail.com";
        var contrasena = "Contrasena123.";
        Rol? rol1 = null;
        var usuario = new Usuario(nombre, apellido, email, contrasena);
        usuario.AgregarRol(rol1);
    }

    [TestMethod]
    public void ConstructorNoVacio_CuandoHayValoresNull_EntoncesCreaUsuarioResponseCorrectamente()
    {
        var nombre = "Diego";
        var apellido = "Herazo";
        var email = "diegoherazo76@gmail.com";
        var contrasena = "Contrasena123.";
        var fechaNacimiento = new DateTime(2020, 12, 12);
        var membresia = "VIP";
        var rol1 = new RolVisitante(fechaNacimiento, membresia);
        var rol2 = new RolAdministrador();
        var rol3 = new RolOperadorDeAtracciones();
        var usuario = new Usuario(nombre, apellido, email, contrasena);
        usuario.AgregarRol(rol1);
        usuario.AgregarRol(rol2);
        usuario.AgregarRol(rol3);
        var usuarioResponse = new UsuarioResponse(usuario);
        usuarioResponse.Nombre = null;
        usuarioResponse.Apellido = null;
        usuarioResponse.Email = null;
        usuarioResponse.Email = null;
        Assert.IsNull(usuarioResponse.Nombre);
        Assert.IsNull(usuarioResponse.Apellido);
        Assert.IsNull(usuarioResponse.Email);
        Assert.AreEqual(rol1.NivelMembresia, usuarioResponse.Roles[0].Membresia);
        Assert.AreEqual(rol1.FechaNacimiento, usuarioResponse.Roles[0].FechaNacimiento);
        Assert.AreEqual(rol1.Nombre, usuarioResponse.Roles[0].Nombre);
        Assert.AreEqual(rol2.Nombre, usuarioResponse.Roles[1].Nombre);
        Assert.AreEqual(rol3.Nombre, usuarioResponse.Roles[2].Nombre);
    }
}
