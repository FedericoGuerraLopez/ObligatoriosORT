using DataAccess.Repositorios.Interfaces;
using Dominio;
using Modelos.Response;
using Moq;
using Servicios;

namespace ServiciosTest;

[TestClass]
public class SesionServicioTest
{
    [TestMethod]
    public void Autenticar_Valido_CreaSesionYDevuelveTokenYRol()
    {
        var u = new Usuario("Ana", "Perez", "ana@x.com", "Passw0rd!");
        u.AgregarRol(new RolVisitante());

        var repoUsuario = new Mock<IRepoUsuario>(MockBehavior.Strict);
        repoUsuario.Setup(r => r.ObtenerUsuarios())
            .Returns(new List<Usuario> { u });

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.Crear(It.Is<Sesion>(s =>
            s.UsuarioId == u.Nfc &&
            s.RolPrincipal != null &&
            s.RolPrincipal.Nombre == "RolVisitante" &&
            s.Token != Guid.Empty)));

        var svc = new SesionServicio(repoUsuario.Object, repoSesion.Object);

        // Act
        Sesion sesion = svc.Autenticar("ana@x.com", "Passw0rd!");

        // Assert
        Assert.IsNotNull(sesion);
        Assert.AreEqual(u.Nfc, sesion.UsuarioId);
        Assert.AreEqual("RolVisitante", sesion.RolPrincipal.Nombre);
        Assert.AreNotEqual(Guid.Empty, sesion.Token);

        repoUsuario.VerifyAll();
        repoSesion.VerifyAll();
    }
}
