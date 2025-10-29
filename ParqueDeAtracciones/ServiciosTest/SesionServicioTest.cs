using System.Security.Authentication;
using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;
using Servicios.Interfaces;

namespace ServiciosTest;

[TestClass]
public class SesionServicioTest
{
    [TestMethod]
    public void Autenticar_Valido_CreaSesionYDevuelveTokenYRoles()
    {
        // Arrange
        var u = new Usuario("Ana", "Perez", "ana@x.com", "Passw0rd!");
        u.AgregarRol(new RolVisitante());
        u.AgregarRol(new RolAdministrador());

        var servicioUsuario = new Mock<IUsuarioServicio>(MockBehavior.Strict);
        servicioUsuario.Setup(r => r.ObtenerUsuarios()).Returns([u]);

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.Crear(It.Is<Sesion>(s =>
            s.UsuarioId == u.Nfc &&
            s.Token != Guid.Empty &&
            s.Roles.Count == 2 &&
            s.Roles.Any(rol => rol.Nombre == "RolVisitante") &&
            s.Roles.Any(rol => rol.Nombre == "RolAdministrador"))));

        var svc = new SesionServicio(repoSesion.Object, servicioUsuario.Object);

        // Act
        Sesion sesion = svc.Autenticar("ana@x.com", "Passw0rd!");

        // Assert
        Assert.IsNotNull(sesion);
        Assert.AreEqual(u.Nfc, sesion.UsuarioId);
        Assert.AreNotEqual(Guid.Empty, sesion.Token);
        Assert.AreEqual(2, sesion.Roles.Count);
        Assert.IsTrue(sesion.Roles.Any(r => r.Nombre == "RolVisitante"));
        Assert.IsTrue(sesion.Roles.Any(r => r.Nombre == "RolAdministrador"));

        servicioUsuario.VerifyAll();
        repoSesion.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidCredentialException))]
    public void Autenticar_EmailInexistente_LanzaInvalidCredentialException()
    {
        // Arrange
        var servicioUsuario = new Mock<IUsuarioServicio>(MockBehavior.Strict);
        servicioUsuario.Setup(r => r.ObtenerUsuarios()).Returns([]);

        var svc = new SesionServicio(Mock.Of<IRepoSesion>(), servicioUsuario.Object);

        // Act
        svc.Autenticar("no@x.com", "Passw0rd!");
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidCredentialException))]
    public void Autenticar_PasswordIncorrecta_LanzaInvalidCredentialException()
    {
        // Arrange
        var u = new Usuario("Ana", "Perez", "ana@x.com", "Correcta1!");
        u.AgregarRol(
            new RolVisitante()); // Tiene rol, pero la password no coincide => usuario null en el FirstOrDefault

        var servicioUsuario = new Mock<IUsuarioServicio>(MockBehavior.Strict);
        servicioUsuario.Setup(r => r.ObtenerUsuarios()).Returns([u]);

        var svc = new SesionServicio(Mock.Of<IRepoSesion>(), servicioUsuario.Object);

        // Act
        svc.Autenticar("ana@x.com", "Passw0rd!"); // distinta
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Autenticar_UsuarioSinRoles_LanzaInvalidOperationException()
    {
        // Arrange
        var u = new Usuario("Ana", "Perez", "ana@x.com", "Passw0rd!");

        var servicioUsuario = new Mock<IUsuarioServicio>(MockBehavior.Strict);
        servicioUsuario.Setup(r => r.ObtenerUsuarios()).Returns([u]);

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict); // no debería llamarse Crear()

        var svc = new SesionServicio(repoSesion.Object, servicioUsuario.Object);

        // Act
        svc.Autenticar("ana@x.com", "Passw0rd!");
    }

    [TestMethod]
    public void Logout_Valido_EliminaSesion()
    {
        // Arrange
        var token = Guid.NewGuid();
        var sesion = new Sesion
        {
            Token = token,
            UsuarioId = Guid.NewGuid(),
            Roles = [new RolVisitante()]
        };

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns(sesion);
        repoSesion.Setup(r => r.Eliminar(sesion));

        var svc = new SesionServicio(repoSesion.Object, Mock.Of<IUsuarioServicio>());

        // Act
        svc.Logout(token);

        // Assert
        repoSesion.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void Logout_TokenInexistente_LanzaKeyNotFoundException()
    {
        // Arrange
        var token = Guid.NewGuid();
        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns((Sesion?)null);

        var svc = new SesionServicio(repoSesion.Object, Mock.Of<IUsuarioServicio>());

        // Act
        svc.Logout(token);
    }

    [TestMethod]
    public void EsValida_DevuelveTrue_CuandoLaSesionExiste()
    {
        // Arrange
        var token = Guid.NewGuid();
        var sesionEnRepo = new Sesion
        {
            Token = token,
            UsuarioId = Guid.NewGuid(),
            Roles = [new RolVisitante()]
        };

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns(sesionEnRepo);

        var servicio = new SesionServicio(repoSesion.Object, Mock.Of<IUsuarioServicio>());

        // Act
        var esValida = servicio.EsValida(token);

        // Assert
        Assert.IsTrue(esValida);
        repoSesion.VerifyAll();
    }

    [TestMethod]
    public void EsValida_DevuelveFalse_CuandoLaSesionNoExiste()
    {
        // Arrange
        var token = Guid.NewGuid();
        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns((Sesion?)null);

        var servicio = new SesionServicio(repoSesion.Object, Mock.Of<IUsuarioServicio>());

        // Act
        var esValida = servicio.EsValida(token);

        // Assert
        Assert.IsFalse(esValida);
        repoSesion.VerifyAll();
    }

    [TestMethod]
    public void ObtenerRolesPorSession_DevuelveListaDeRoles_CuandoLaSesionExiste()
    {
        // Arrange
        var token = Guid.NewGuid();
        var sesionEnRepo = new Sesion
        {
            Token = token,
            UsuarioId = Guid.NewGuid(),
            Roles = [new RolAdministrador(), new RolVisitante()]
        };

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns(sesionEnRepo);

        var servicio = new SesionServicio(repoSesion.Object, Mock.Of<IUsuarioServicio>());

        // Act
        List<string> roles = servicio.ObtenerRolesPorSession(token);

        // Assert
        Assert.IsNotNull(roles);
        Assert.AreEqual(2, roles.Count);
        CollectionAssert.Contains(roles, "RolAdministrador");
        CollectionAssert.Contains(roles, "RolVisitante");
        repoSesion.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(UnauthorizedAccessException))]
    public void ObtenerRolesPorSession_TokenInexistente_LanzaUnauthorized()
    {
        // Arrange
        var token = Guid.NewGuid();
        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns((Sesion?)null);

        var servicio = new SesionServicio(repoSesion.Object, Mock.Of<IUsuarioServicio>());

        // Act
        servicio.ObtenerRolesPorSession(token);
    }

    [TestMethod]
    public void ObtenerUsuarioIdPorToken_TokenValido_DevuelveUsuario()
    {
        // Arrange
        var token = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var sesion = new Sesion { Token = token, UsuarioId = usuarioId, Roles = [new RolVisitante()] };
        var usuario = new Usuario("Ana", "Perez", "ana@x.com", "Passw0rd!") { Nfc = usuarioId };

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns(sesion);

        var servicioUsuario = new Mock<IUsuarioServicio>(MockBehavior.Strict);
        servicioUsuario.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(usuario);

        var servicio = new SesionServicio(repoSesion.Object, servicioUsuario.Object );

        // Act
        Usuario result = servicio.ObtenerUsuarioIdPorToken(token);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(usuario, result);
        repoSesion.VerifyAll();
        servicioUsuario.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(UnauthorizedAccessException))]
    public void ObtenerUsuarioIdPorToken_TokenInexistente_LanzaUnauthorized()
    {
        // Arrange
        var token = Guid.NewGuid();
        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns((Sesion?)null);

        var servicio = new SesionServicio(repoSesion.Object, Mock.Of<IUsuarioServicio>());

        // Act
        servicio.ObtenerUsuarioIdPorToken(token);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ObtenerUsuarioIdPorToken_SesionSinUsuario_LanzaNotFound()
    {
        // Arrange
        var token = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var sesion = new Sesion { Token = token, UsuarioId = usuarioId, Roles = [new RolVisitante()] };

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(token)).Returns(sesion);

        var repoUsuario = new Mock<IRepoUsuario>(MockBehavior.Strict);
        repoUsuario.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns((Usuario?)null);

        var servicio = new SesionServicio(repoSesion.Object, Mock.Of<IUsuarioServicio>());

        // Act
        servicio.ObtenerUsuarioIdPorToken(token);
    }
}
