using Dominio;

namespace DominioTests;

[TestClass]
public class SesionTests
{
    [TestMethod]
    public void Ctor_Valido_AsignaCamposYGeneraToken()
    {
        var usuarioId = Guid.NewGuid();
        var roles = new List<Rol> { new RolVisitante() };

        var sesion = new Sesion(usuarioId, roles);

        Assert.AreEqual(usuarioId, sesion.UsuarioId);
        Assert.AreNotEqual(Guid.Empty, sesion.Token);
        Assert.IsNotNull(sesion.Roles);
        Assert.AreEqual(1, sesion.Roles.Count);
        Assert.IsInstanceOfType(sesion.Roles[0], typeof(RolVisitante));
    }

    [TestMethod]
    public void Setters_PermitenReasignarValores()
    {
        var sesion = new Sesion();

        var nuevoToken = Guid.NewGuid();
        var nuevoUsuarioId = Guid.NewGuid();
        var nuevosRoles = new List<Rol> { new RolVisitante() };

        sesion.Token = nuevoToken;
        sesion.UsuarioId = nuevoUsuarioId;
        sesion.Roles = nuevosRoles;

        Assert.AreEqual(nuevoToken, sesion.Token);
        Assert.AreEqual(nuevoUsuarioId, sesion.UsuarioId);
        Assert.AreSame(nuevosRoles, sesion.Roles);
        Assert.AreEqual(1, sesion.Roles.Count);
        Assert.IsInstanceOfType(sesion.Roles[0], typeof(RolVisitante));
    }

    [TestMethod]
    public void Ctor_ParametroVacio_CreaDefault()
    {
        var s = new Sesion();

        // Por el nuevo diseño, el ctor por defecto NO setea Token ni UsuarioId
        Assert.AreEqual(Guid.Empty, s.Token);
        Assert.AreEqual(Guid.Empty, s.UsuarioId);
        Assert.IsNotNull(s.Roles);
        Assert.AreEqual(0, s.Roles.Count);
    }

    [TestMethod]
    public void Getter_Setter_UsuarioId_RespetaAsignacionValida()
    {
        var s = new Sesion();
        var nuevo = Guid.NewGuid();

        s.UsuarioId = nuevo;

        Assert.AreEqual(nuevo, s.UsuarioId);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Setter_UsuarioId_Empty_Lanza()
    {
        var s = new Sesion();
        s.UsuarioId = Guid.Empty;
    }

    [TestMethod]
    public void Getter_Setter_Token_RespetaAsignacionValida()
    {
        var s = new Sesion();
        var t = Guid.NewGuid();

        s.Token = t;

        Assert.AreEqual(t, s.Token);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Setter_Token_Empty_Lanza()
    {
        var s = new Sesion();
        s.Token = Guid.Empty;
    }

    [TestMethod]
    public void Getter_Setter_Roles_RespetaAsignacionValida()
    {
        var s = new Sesion();
        var roles = new List<Rol> { new RolVisitante() };

        s.Roles = roles;

        Assert.AreSame(roles, s.Roles);
        Assert.AreEqual(1, s.Roles.Count);
        Assert.IsInstanceOfType(s.Roles[0], typeof(RolVisitante));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Setter_Roles_Null_Lanza()
    {
        var s = new Sesion();
        s.Roles = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Ctor_RolesNull_LanzaArgumentNullException()
    {
        var usuarioId = Guid.NewGuid();
        _ = new Sesion(usuarioId, null!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Ctor_SinRoles_LanzaArgumentException()
    {
        var usuarioId = Guid.NewGuid();
        _ = new Sesion(usuarioId, Enumerable.Empty<Rol>());
    }
}
