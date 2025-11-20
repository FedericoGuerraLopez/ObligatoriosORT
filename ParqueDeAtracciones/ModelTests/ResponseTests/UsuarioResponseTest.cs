using Dominio;
using Modelos.Response;

namespace ModelTests.ResponseTests;

[TestClass]
public class UsuarioResponseTest
{
    private string nombre = null!;
    private string apellido = null!;
    private string contrasena = null!;
    private string email = null!;
    private string _membresiaVip = null!;
    private DateTime fechaNacimiento = DateTime.MinValue;
    private Usuario usuario = null!;
    private RolAdministrador _rolAdmin = null!;
    private RolVisitante _rolVisitanteVIP = null!;
    private RolOperadorDeAtracciones _rolOperador = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        nombre = "Diego";
        apellido = "Herazo";
        email = "Diego@gmail.com";
        contrasena = "CafeCafe76!";
        _membresiaVip = "VIP";
        fechaNacimiento = new DateTime(1976, 04, 14);
        usuario = new Usuario(nombre, apellido, email, contrasena);

        _rolAdmin = new RolAdministrador();
        _rolOperador = new RolOperadorDeAtracciones();
        _rolVisitanteVIP = new RolVisitante(fechaNacimiento, _membresiaVip);
    }

    [TestMethod]
    public void ConstructorNoVacio_CreaUsuarioResponseCorrectamente()
    {
        usuario.AgregarRol(_rolVisitanteVIP);
        usuario.AgregarRol(_rolAdmin);
        usuario.AgregarRol(_rolOperador);

        var usuarioResponse = new UsuarioResponse(usuario);

        Assert.AreEqual(nombre, usuarioResponse.Nombre);
        Assert.AreEqual(apellido, usuarioResponse.Apellido);
        Assert.AreEqual(email, usuarioResponse.Email);
        Assert.AreEqual(_rolVisitanteVIP.NivelMembresia, usuarioResponse.Roles[0].Membresia);
        Assert.AreEqual(_rolVisitanteVIP.FechaNacimiento, usuarioResponse.Roles[0].FechaNacimiento);
        Assert.AreEqual(_rolVisitanteVIP.Nombre, usuarioResponse.Roles[0].Nombre);
        Assert.AreEqual(_rolAdmin.Nombre, usuarioResponse.Roles[1].Nombre);
        Assert.AreEqual(_rolOperador.Nombre, usuarioResponse.Roles[2].Nombre);
        Assert.AreEqual(usuarioResponse.Tickets.Count, 0);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConstructorNoVacio_CuandoHayRolIncorrecto_EntoncesLanzaExcepcion()
    {
        Rol? rolIncorrecto = null;

        usuario.AgregarRol(rolIncorrecto);
    }

    [TestMethod]
    public void ConstructorNoVacio_CuandoHayValoresNull_EntoncesCreaUsuarioResponseCorrectamente()
    {
        usuario.AgregarRol(_rolVisitanteVIP);
        usuario.AgregarRol(_rolAdmin);
        usuario.AgregarRol(_rolOperador);

        var usuarioResponse = new UsuarioResponse(usuario);

        usuarioResponse.Nombre = null;
        usuarioResponse.Apellido = null;
        usuarioResponse.Email = null;
        usuarioResponse.Email = null;
        Assert.IsNull(usuarioResponse.Nombre);
        Assert.IsNull(usuarioResponse.Apellido);
        Assert.IsNull(usuarioResponse.Email);
        Assert.AreEqual(_rolVisitanteVIP.NivelMembresia, usuarioResponse.Roles[0].Membresia);
        Assert.AreEqual(_rolVisitanteVIP.FechaNacimiento, usuarioResponse.Roles[0].FechaNacimiento);
        Assert.AreEqual(_rolVisitanteVIP.Nombre, usuarioResponse.Roles[0].Nombre);
        Assert.AreEqual(_rolAdmin.Nombre, usuarioResponse.Roles[1].Nombre);
        Assert.AreEqual(_rolOperador.Nombre, usuarioResponse.Roles[2].Nombre);
    }

    [TestMethod]
    public void ConstructorNoVacio_MapeaPropiedadesYListasCorrectamente()
    {
        usuario.AgregarRol(_rolVisitanteVIP);
        usuario.AgregarRol(_rolAdmin);
        usuario.AgregarRol(_rolOperador);

        var ticket = new Ticket();
        var visita = new Visita();
        usuario.Tickets.Add(ticket);
        usuario.Visitas.Add(visita);

        var usuarioResponse = new UsuarioResponse(usuario);

        Assert.AreEqual(usuario.Nfc, usuarioResponse.Id);
        Assert.AreEqual(nombre, usuarioResponse.Nombre);
        Assert.AreEqual(apellido, usuarioResponse.Apellido);
        Assert.AreEqual(email, usuarioResponse.Email);
        Assert.AreEqual(0, usuarioResponse.Puntos);

        Assert.AreEqual(3, usuarioResponse.Roles.Count);
        Assert.AreEqual(_rolVisitanteVIP.NivelMembresia, usuarioResponse.Roles[0].Membresia);
        Assert.AreEqual(_rolVisitanteVIP.FechaNacimiento, usuarioResponse.Roles[0].FechaNacimiento);
        Assert.AreEqual(_rolVisitanteVIP.Nombre, usuarioResponse.Roles[0].Nombre);
        Assert.AreEqual(_rolAdmin.Nombre, usuarioResponse.Roles[1].Nombre);
        Assert.AreEqual(_rolOperador.Nombre, usuarioResponse.Roles[2].Nombre);

        Assert.AreEqual(1, usuarioResponse.Tickets.Count);
        Assert.AreEqual(1, usuarioResponse.Visitas.Count);
    }

    [TestMethod]
    public void ConstructorConPuntos_SetearPuntosCorrectamente()
    {
        usuario.AgregarRol(_rolVisitanteVIP);
        var puntos = 120;

        var usuarioResponse = new UsuarioResponse(usuario, puntos);

        Assert.AreEqual(usuario.Nfc, usuarioResponse.Id);
        Assert.AreEqual(nombre, usuarioResponse.Nombre);
        Assert.AreEqual(apellido, usuarioResponse.Apellido);
        Assert.AreEqual(email, usuarioResponse.Email);
        Assert.AreEqual(puntos, usuarioResponse.Puntos);
    }
}
