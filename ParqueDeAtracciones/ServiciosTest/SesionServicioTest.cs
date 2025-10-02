using System.Security.Authentication;
using DataAccess.Repositorios.Interfaces;
using Dominio;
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
            .Returns([u]);

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.Crear(It.Is<Sesion>(s =>
            s.UsuarioId == u.Nfc &&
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

    [TestMethod]
    [ExpectedException(typeof(InvalidCredentialException))]
    public void Autenticar_EmailInexistente_LanzaInvalidCredentialException()
    {
        var repoUsuario = new Mock<IRepoUsuario>(MockBehavior.Strict);
        repoUsuario.Setup(r => r.ObtenerUsuarios()).Returns([]);
        var svc = new SesionServicio(repoUsuario.Object, Mock.Of<IRepoSesion>());
        svc.Autenticar("no@x.com", "Passw0rd!");
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidCredentialException))]
    public void Autenticar_PasswordIncorrecta_LanzaInvalidCredentialException()
    {
        var u = new Usuario("Ana", "Perez", "ana@x.com", "Correcta1!");
        var repoUsuario = new Mock<IRepoUsuario>(MockBehavior.Strict);
        repoUsuario.Setup(r => r.ObtenerUsuarios()).Returns([u]);

        var svc = new SesionServicio(repoUsuario.Object, Mock.Of<IRepoSesion>());
        svc.Autenticar("ana@x.com", "Passw0rd!"); // distinta
    }

    [TestMethod]
    public void Logout_Valido_EliminaSesion()
    {
        var token = Guid.NewGuid();
        var sesion = new Sesion { Token = token, UsuarioId = Guid.NewGuid(), RolPrincipal = new RolVisitante() };

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns(sesion);
        repoSesion.Setup(r => r.Eliminar(sesion));

        var svc = new SesionServicio(Mock.Of<IRepoUsuario>(), repoSesion.Object);
        svc.Logout(token);

        repoSesion.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void Logout_TokenInexistente_LanzaKeyNotFoundException()
    {
        var token = Guid.NewGuid();
        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns((Sesion?)null);

        var svc = new SesionServicio(Mock.Of<IRepoUsuario>(), repoSesion.Object);
        svc.Logout(token);
    }

    [TestMethod]
    public void EsValida_DevuelveTrue_CuandoLaSesionExiste()
    {
        // Arrange
        var token = Guid.NewGuid();
        var sesionEnRepo = new Sesion { Token = token, UsuarioId = Guid.NewGuid(), RolPrincipal = new RolVisitante() };

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns(sesionEnRepo);

        var servicio = new SesionServicio(Mock.Of<IRepoUsuario>(), repoSesion.Object);

        // Act
        var esValida = servicio.EsValida(token);

        // Assert
        Assert.IsTrue(esValida);
        repoSesion.VerifyAll();
    }

    [TestMethod]
    public void ObtenerRolPorSession_DevuelveNombreDelRol_CuandoLaSesionExiste()
    {
        // Arrange
        var token = Guid.NewGuid();
        var sesionEnRepo =
            new Sesion { Token = token, UsuarioId = Guid.NewGuid(), RolPrincipal = new RolAdministrador() };

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns(sesionEnRepo);

        var servicio = new SesionServicio(Mock.Of<IRepoUsuario>(), repoSesion.Object);

        // Act
        var nombreRol = servicio.ObtenerRolPorSession(token);

        // Assert
        Assert.AreEqual(nameof(RolAdministrador), nombreRol); // "RolAdministrador" con tu modelo actual
        repoSesion.VerifyAll();
    }

    [TestMethod]
    public void ObtenerUsuarioIdPorToken_TokenValido_DevuelveUsuarioId()
    {
        var token = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var sesion = new Sesion { Token = token, UsuarioId = usuarioId, RolPrincipal = new RolVisitante() };
        var usuario = new Usuario("Ana", "Perez", "ana@x.com", "Passw0rd!") { Nfc = usuarioId };

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns(sesion);

        var repoUsuario = new Mock<IRepoUsuario>(MockBehavior.Strict);
        repoUsuario.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(usuario);

        var servicio = new SesionServicio(repoUsuario.Object, repoSesion.Object);

        // Act
        Usuario result = servicio.ObtenerUsuarioIdPorToken(token);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(usuario, result);
        repoSesion.VerifyAll();
        repoUsuario.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(UnauthorizedAccessException))]
    public void ObtenerUsuarioIdPorToken_TokenInexistente_LanzaUnauthorized()
    {
        var token = Guid.NewGuid();
        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns((Sesion?)null);

        var servicio = new SesionServicio(Mock.Of<IRepoUsuario>(), repoSesion.Object);

        servicio.ObtenerUsuarioIdPorToken(token);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ObtenerUsuarioIdPorToken_SesionSinUsuario_LanzaNotFound()
    {
        var token = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var sesion = new Sesion { Token = token, UsuarioId = usuarioId };

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns(sesion);

        var repoUsuario = new Mock<IRepoUsuario>(MockBehavior.Strict);
        repoUsuario.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns((Usuario?)null);

        var servicio = new SesionServicio(repoUsuario.Object, repoSesion.Object);

        servicio.ObtenerUsuarioIdPorToken(token);
    }
}
