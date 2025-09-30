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

}
