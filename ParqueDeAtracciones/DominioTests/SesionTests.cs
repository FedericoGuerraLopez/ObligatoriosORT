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
    public void Ctor_ParametroVacio_PermiteObjetoSinValores()
    {
        var sesion = new Sesion();
        Assert.AreEqual(Guid.Empty, sesion.UsuarioId);
        Assert.IsNull(sesion.RolPrincipal);
        Assert.AreNotEqual(Guid.Empty, sesion.Token);
    }
}
