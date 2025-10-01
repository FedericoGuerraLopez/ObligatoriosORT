using Dominio;

namespace DominioTests;

[TestClass]
public class SesionTests
{
    [TestMethod]
    public void Ctor_Valido_AsignaCamposYGeneraToken()
    {
        var usuarioId = Guid.NewGuid();
        var rol = new RolVisitante();
        var sesion = new Sesion(usuarioId, rol);
        Assert.AreEqual(usuarioId, sesion.UsuarioId);
        Assert.AreSame(rol, sesion.RolPrincipal);
        Assert.AreNotEqual(Guid.Empty, sesion.Token);
    }

    [TestMethod]
    public void Setters_PermitenReasignarValores()
    {
        var sesion = new Sesion();

        var nuevoToken = Guid.NewGuid();
        var nuevoUsuarioId = Guid.NewGuid();
        var nuevoRol = new RolVisitante();

        sesion.Token = nuevoToken;
        sesion.UsuarioId = nuevoUsuarioId;
        sesion.RolPrincipal = nuevoRol;

        Assert.AreEqual(nuevoToken, sesion.Token);
        Assert.AreEqual(nuevoUsuarioId, sesion.UsuarioId);
        Assert.AreSame(nuevoRol, sesion.RolPrincipal);
    }

    [TestMethod]
    public void Ctor_ParametroVacio_CreaDefault()
    {
        var s = new Sesion();

        Assert.AreNotEqual(Guid.Empty, s.Token);
        Assert.AreNotEqual(Guid.Empty, s.UsuarioId);
        Assert.IsNotNull(s.RolPrincipal);
        Assert.IsInstanceOfType(s.RolPrincipal, typeof(RolVisitante));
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
    public void Getter_Setter_RolPrincipal_RespetaAsignacionValida()
    {
        var s = new Sesion();
        var rol = new RolVisitante();

        s.RolPrincipal = rol;

        Assert.AreSame(rol, s.RolPrincipal);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Setter_RolPrincipal_Null_Lanza()
    {
        var s = new Sesion();
        s.RolPrincipal = null!;
    }
}
