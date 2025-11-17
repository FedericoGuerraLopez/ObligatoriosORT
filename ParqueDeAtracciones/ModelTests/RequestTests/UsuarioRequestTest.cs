using Dominio;
using Modelos.Request;

namespace ModelTests.RequestTests;

[TestClass]
public class UsuarioRequestTest
{
    private string nombre = null!;
    private string apellido = null!;
    private string contrasena = null!;
    private string email = null!;
    private string membresia = null!;
    private DateTime fechaNacimiento = DateTime.MinValue;
    private RolRequest _rolRequestVisitante = null!;
    private RolRequest _rolRequestOperador = null!;
    private RolRequest _rolRequestAdmin = null!;
    private List<Guid> ticketsIds = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        nombre = "Diego";
        apellido = "Herazo";
        email = "Diego@gmail.com";
        contrasena = "CafeCafe76!";
        membresia = "Estándar";
        fechaNacimiento = new DateTime(1976, 04, 14);
        _rolRequestVisitante = new RolRequest("RolVisitante", fechaNacimiento, membresia);
        _rolRequestOperador = new RolRequest("RolOperadorDeAtracciones", null, null);
        _rolRequestAdmin = new RolRequest("RolAdministrador", null, null);
        ticketsIds = new List<Guid> { Guid.NewGuid() };
    }

    [TestMethod]
    public void NuevoUsuarioRequest_CuandoConstructorNoEsVacio_EntoncesCreaUsuarioRequestCorrectamente()
    {
        List<RolRequest> roles = new List<RolRequest> { _rolRequestAdmin };

        var usuario = new UsuarioRequest(nombre, apellido, email, contrasena, roles, ticketsIds);

        Assert.IsNotNull(usuario);
        Assert.IsInstanceOfType(usuario, typeof(UsuarioRequest));
        Assert.IsNotNull(usuario.TicketsIds);
        Assert.AreEqual(1, usuario.TicketsIds.Count);
    }

    [TestMethod]
    public void UsuarioRequest_CuandoLlamoAToEntity_EntoncesConvierteAUsuarioSinTickets()
    {
        List<RolRequest> roles = new List<RolRequest>
        {
            _rolRequestAdmin,
            _rolRequestVisitante,
            _rolRequestOperador
        };

        var usuarioRequest = new UsuarioRequest(nombre, apellido, email, contrasena, roles, ticketsIds);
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
        string? membresiaNula = null;
        var rolRequestVisitanteSinMembresia =
            new RolRequest("RolVisitante", fechaNacimiento, membresiaNula);

        List<RolRequest> roles = new List<RolRequest>
        {
            _rolRequestAdmin,
            _rolRequestOperador,
            rolRequestVisitanteSinMembresia
        };

        var usuarioRequest = new UsuarioRequest(nombre, apellido, email, contrasena, roles, ticketsIds);
        Usuario usuario = usuarioRequest.ToEntity();

        Assert.IsNotNull(usuario);
    }

    [TestMethod]
    public void UsuarioRequest_ConListaTicketsVacia_CreaCorrectamente()
    {
        List<RolRequest> roles = new List<RolRequest> { _rolRequestAdmin };

        var usuarioRequest = new UsuarioRequest(
            nombre,
            apellido,
            email,
            contrasena,
            roles,
            new List<Guid>());

        Assert.IsNotNull(usuarioRequest.TicketsIds);
        Assert.AreEqual(0, usuarioRequest.TicketsIds.Count);
    }

    [TestMethod]
    public void UsuarioRequest_CuandoUsoSetters_EntoncesAsignaCorrectamente()
    {
        var usuarioRequest = new UsuarioRequest(
            nombre,
            apellido,
            email,
            contrasena,
            new List<RolRequest>(),
            new List<Guid>());

        usuarioRequest.Nombre = "Juan";
        usuarioRequest.Apellido = "Perez";
        usuarioRequest.Email = "juan@mail.com";
        usuarioRequest.Contrasena = "Juan123!";
        usuarioRequest.Roles = new List<RolRequest> { new RolRequest("RolAdministrador", null, null) };
        usuarioRequest.TicketsIds = new List<Guid> { Guid.NewGuid() };

        Assert.AreEqual("Juan", usuarioRequest.Nombre);
        Assert.AreEqual("Perez", usuarioRequest.Apellido);
        Assert.AreEqual("juan@mail.com", usuarioRequest.Email);
        Assert.AreEqual("Juan123!", usuarioRequest.Contrasena);
        Assert.AreEqual(1, usuarioRequest.Roles.Count);
        Assert.AreEqual(1, usuarioRequest.TicketsIds!.Count);
    }
}
