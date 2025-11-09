using Dominio;
using Modelos.Request;

namespace ModelTests.RequestTests;

[TestClass]
public class UsuarioRequestTest
{
    [TestMethod]
    public void NuevoUsuarioRequest_CuandoConstructorNoEsVacio_EntoncesCreaUsuarioRequestCorrectamente()
    {
        var nombre = "Diego";
        var apellido = "Herazo";
        var email = "Diego@gmail.com";
        var contrasena = "CafeCafe76!";
        var rolRequests = new List<RolRequest>();
        var rolRequest = new RolRequest("RolAdministrador", null, null);
        rolRequests.Add(rolRequest);
        var ticketsIds = new List<Guid> { Guid.NewGuid() };
        var usuario = new UsuarioRequest(nombre, apellido, email, contrasena, rolRequests, ticketsIds);
        Assert.IsNotNull(usuario);
        Assert.IsInstanceOfType(usuario, typeof(UsuarioRequest));
        Assert.IsNotNull(usuario.TicketsIds);
        Assert.AreEqual(1, usuario.TicketsIds.Count);
    }

    [TestMethod]
    public void UsuarioRequest_CuandoLlamoAToEntity_EntoncesConvierteAUsuarioSinTickets()
    {
        var nombre = "Diego";
        var apellido = "Herazo";
        var email = "Diego@gmail.com";
        var contrasena = "CafeCafe76!";
        var fechaNacimiento = new DateTime(1976, 04, 14);
        var membresia = "Estándar";
        var rolRequests = new List<RolRequest>();
        var rolRequest1 = new RolRequest("RolAdministrador", null, null);
        var rolRequest2 = new RolRequest("RolVisitante", fechaNacimiento, membresia);
        var rolRequest3 = new RolRequest("RolOperadorDeAtracciones", null, null);
        rolRequests.Add(rolRequest1);
        rolRequests.Add(rolRequest2);
        rolRequests.Add(rolRequest3);
        var ticketsIds = new List<Guid> { Guid.NewGuid() };
        var usuarioRequest = new UsuarioRequest(nombre, apellido, email, contrasena, rolRequests, ticketsIds);
        Usuario usuario = usuarioRequest.ToEntity();
        Assert.IsNotNull(usuario);
        Assert.AreEqual(nombre, usuario.Nombre);
        Assert.AreEqual(apellido, usuario.Apellido);
        Assert.AreEqual(email, usuario.Correo);
        Assert.AreEqual(contrasena, usuario.Contrasena);
        Assert.AreEqual(0, usuario.Tickets.Count);
        var rol1 = new RolAdministrador();
        var rol2 = new RolVisitante(fechaNacimiento, membresia);
        var rol3 = new RolOperadorDeAtracciones();
        Assert.AreEqual(usuario.Roles[0].Nombre, rol1.Nombre);
        Assert.AreEqual(usuario.Roles[1].Nombre, rol2.Nombre);
        Assert.AreEqual(usuario.Roles[2].Nombre, rol3.Nombre);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void UsuarioRequest_CuandoEsRolVisitanteYMembresiaEsNull_EntoncesLanzaExcepcion()
    {
        var nombre = "Diego";
        var apellido = "Herazo";
        var email = "Diego@gmail.com";
        var contrasena = "CafeCafe76!";
        var fechaNacimiento = new DateTime(1976, 04, 14);
        string? membresia = null;
        var rolRequests = new List<RolRequest>();
        var rolRequest1 = new RolRequest("RolAdministrador", null, null);
        var rolRequest2 = new RolRequest("RolVisitante", fechaNacimiento, membresia);
        var rolRequest3 = new RolRequest("RolOperadorDeAtracciones", null, null);
        rolRequests.Add(rolRequest1);
        rolRequests.Add(rolRequest2);
        rolRequests.Add(rolRequest3);
        var ticketsIds = new List<Guid>();
        var usuarioRequest = new UsuarioRequest(nombre, apellido, email, contrasena, rolRequests, ticketsIds);
        Usuario usuario = usuarioRequest.ToEntity();
        Assert.IsNotNull(usuario);
    }

    [TestMethod]
    public void UsuarioRequest_ConListaTicketsVacia_CreaCorrectamente()
    {
        var rolRequests = new List<RolRequest> { new("RolAdministrador", null, null) };
        var usuario = new UsuarioRequest("Diego", "Herazo", "Diego@mail.com", "Pass123!", rolRequests, []);
        Assert.IsNotNull(usuario.TicketsIds);
        Assert.AreEqual(0, usuario.TicketsIds.Count);
    }

    [TestMethod]
    public void UsuarioRequest_CuandoUsoSetters_EntoncesAsignaCorrectamente()
    {
        var usuarioRequest = new UsuarioRequest("a", "b", "c@d.com", "Pass123!", [], null);
        usuarioRequest.Nombre = "Juan";
        usuarioRequest.Apellido = "Perez";
        usuarioRequest.Email = "juan@mail.com";
        usuarioRequest.Contrasena = "Juan123!";
        usuarioRequest.Roles = [new RolRequest("RolAdministrador", null, null)];
        usuarioRequest.TicketsIds = [Guid.NewGuid()];
        Assert.AreEqual("Juan", usuarioRequest.Nombre);
        Assert.AreEqual("Perez", usuarioRequest.Apellido);
        Assert.AreEqual("juan@mail.com", usuarioRequest.Email);
        Assert.AreEqual("Juan123!", usuarioRequest.Contrasena);
        Assert.AreEqual(1, usuarioRequest.Roles.Count);
        Assert.AreEqual(1, usuarioRequest.TicketsIds!.Count);
    }
}
