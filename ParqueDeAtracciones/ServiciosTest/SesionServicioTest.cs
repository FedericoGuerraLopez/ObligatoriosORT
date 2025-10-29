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
    private Mock<IRepoSesion> mockRepoSesion = null!;
    private Mock<IUsuarioServicio> mockUsuarioServicio = null!;
    private Usuario usuarioBase = null!;
    private Guid tokenBase;
    [TestInitialize]
    public void OnInitialize()
    {
        mockRepoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        mockUsuarioServicio = new Mock<IUsuarioServicio>(MockBehavior.Strict);

        usuarioBase = new Usuario("Ana", "Perez", "ana@x.com", "Passw0rd!");
        tokenBase = Guid.NewGuid();
    }

    [TestMethod]
    public void Autenticar_Valido_CreaSesionYDevuelveTokenYRoles()
    {
        usuarioBase.AgregarRol(new RolVisitante());
        usuarioBase.AgregarRol(new RolAdministrador());

        mockUsuarioServicio.Setup(r => r.ObtenerUsuarios()).Returns([usuarioBase]);

        mockRepoSesion.Setup(r => r.Crear(It.Is<Sesion>(s =>
            s.UsuarioId == usuarioBase.Nfc &&
            s.Token != Guid.Empty &&
            s.Roles.Count == 2 &&
            s.Roles.Any(rol => rol.Nombre == "RolVisitante") &&
            s.Roles.Any(rol => rol.Nombre == "RolAdministrador"))));

        var servicio = new SesionServicio(mockRepoSesion.Object, mockUsuarioServicio.Object);

        Sesion sesion = servicio.Autenticar("ana@x.com", "Passw0rd!");

        Assert.IsNotNull(sesion);
        Assert.AreEqual(usuarioBase.Nfc, sesion.UsuarioId);
        Assert.AreNotEqual(Guid.Empty, sesion.Token);
        Assert.AreEqual(2, sesion.Roles.Count);
        Assert.IsTrue(sesion.Roles.Any(r => r.Nombre == "RolVisitante"));
        Assert.IsTrue(sesion.Roles.Any(r => r.Nombre == "RolAdministrador"));
        mockUsuarioServicio.VerifyAll();
        mockRepoSesion.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidCredentialException))]
    public void Autenticar_EmailInexistente_LanzaInvalidCredentialException()
    {
        mockUsuarioServicio.Setup(r => r.ObtenerUsuarios()).Returns([]);

        var svc = new SesionServicio(Mock.Of<IRepoSesion>(), mockUsuarioServicio.Object);

        svc.Autenticar("no@x.com", "Passw0rd!");
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidCredentialException))]
    public void Autenticar_PasswordIncorrecta_LanzaInvalidCredentialException()
    {
        var usuarioConOtraPassword = new Usuario("Ana", "Perez", "ana2@x.com", "Correcta1!");
        usuarioConOtraPassword.AgregarRol(new RolVisitante());

        mockUsuarioServicio.Setup(r => r.ObtenerUsuarios()).Returns([usuarioBase]);
        var servicio = new SesionServicio(Mock.Of<IRepoSesion>(), mockUsuarioServicio.Object);

        servicio.Autenticar("ana2@x.com", "Passw0rd!");
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Autenticar_UsuarioSinRoles_LanzaInvalidOperationException()
    {
        mockUsuarioServicio.Setup(r => r.ObtenerUsuarios()).Returns([usuarioBase]);

        var servicio = new SesionServicio(mockRepoSesion.Object, mockUsuarioServicio.Object);

        servicio.Autenticar("ana@x.com", "Passw0rd!");
    }

    [TestMethod]
    public void Logout_Valido_EliminaSesion()
    {
        var sesion = new Sesion
        {
            Token = tokenBase,
            UsuarioId = Guid.NewGuid(),
            Roles = [new RolVisitante()]
        };

        mockRepoSesion.Setup(r => r.ObtenerPorToken(tokenBase)).Returns(sesion);
        mockRepoSesion.Setup(r => r.Eliminar(sesion));

        var servicio = new SesionServicio(mockRepoSesion.Object, Mock.Of<IUsuarioServicio>());
        servicio.Logout(tokenBase);

        mockRepoSesion.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void Logout_TokenInexistente_LanzaKeyNotFoundException()
    {
        mockRepoSesion.Setup(r => r.ObtenerPorToken(tokenBase)).Returns((Sesion?)null);

        var servicio = new SesionServicio(mockRepoSesion.Object, Mock.Of<IUsuarioServicio>());

        servicio.Logout(tokenBase);
    }

    [TestMethod]
    public void EsValida_DevuelveTrue_CuandoLaSesionExiste()
    {
        var sesionEnRepo = new Sesion
        {
            Token = tokenBase,
            UsuarioId = Guid.NewGuid(),
            Roles = [new RolVisitante()]
        };

        mockRepoSesion.Setup(r => r.ObtenerPorToken(tokenBase)).Returns(sesionEnRepo);
        var servicio = new SesionServicio(mockRepoSesion.Object, Mock.Of<IUsuarioServicio>());
        var esValida = servicio.EsValida(tokenBase);

        Assert.IsTrue(esValida);
        mockRepoSesion.VerifyAll();
    }

    [TestMethod]
    public void EsValida_DevuelveFalse_CuandoLaSesionNoExiste()
    {
        mockRepoSesion.Setup(r => r.ObtenerPorToken(tokenBase)).Returns((Sesion?)null);

        var servicio = new SesionServicio(mockRepoSesion.Object, Mock.Of<IUsuarioServicio>());
        var esValida = servicio.EsValida(tokenBase);

        Assert.IsFalse(esValida);
        mockRepoSesion.VerifyAll();
    }

    [TestMethod]
    public void ObtenerRolesPorSession_DevuelveListaDeRoles_CuandoLaSesionExiste()
    {
        var sesionEnRepo = new Sesion
        {
            Token = tokenBase,
            UsuarioId = Guid.NewGuid(),
            Roles = [new RolAdministrador(), new RolVisitante()]
        };

        mockRepoSesion.Setup(r => r.ObtenerPorToken(tokenBase)).Returns(sesionEnRepo);

        var servicio = new SesionServicio(mockRepoSesion.Object, Mock.Of<IUsuarioServicio>());

        List<string> roles = servicio.ObtenerRolesPorSession(tokenBase);

        Assert.IsNotNull(roles);
        Assert.AreEqual(2, roles.Count);
        CollectionAssert.Contains(roles, "RolAdministrador");
        CollectionAssert.Contains(roles, "RolVisitante");
        mockRepoSesion.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(UnauthorizedAccessException))]
    public void ObtenerRolesPorSession_TokenInexistente_LanzaUnauthorized()
    {
        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion.Setup(r => r.ObtenerPorToken(tokenBase)).Returns((Sesion?)null);

        var servicio = new SesionServicio(repoSesion.Object, Mock.Of<IUsuarioServicio>());

        servicio.ObtenerRolesPorSession(tokenBase);
    }

    [TestMethod]
    public void ObtenerUsuarioIdPorToken_TokenValido_DevuelveUsuario()
    {
        var usuarioId = Guid.NewGuid();
        var sesion = new Sesion { Token = tokenBase, UsuarioId = usuarioId, Roles = [new RolVisitante()] };
        var usuario = new Usuario("Ana", "Perez", "ana@x.com", "Passw0rd!") { Nfc = usuarioId };

        mockRepoSesion.Setup(r => r.ObtenerPorToken(tokenBase)).Returns(sesion);
        mockUsuarioServicio.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(usuario);
        var servicio = new SesionServicio(mockRepoSesion.Object, mockUsuarioServicio.Object );
        Usuario result = servicio.ObtenerUsuarioIdPorToken(tokenBase);

        Assert.IsNotNull(result);
        Assert.AreEqual(usuario, result);
        mockRepoSesion.VerifyAll();
        mockUsuarioServicio.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(UnauthorizedAccessException))]
    public void ObtenerUsuarioIdPorToken_TokenInexistente_LanzaUnauthorized()
    {
        mockRepoSesion.Setup(r => r.ObtenerPorToken(tokenBase)).Returns((Sesion?)null);

        var servicio = new SesionServicio(mockRepoSesion.Object, Mock.Of<IUsuarioServicio>());

        servicio.ObtenerUsuarioIdPorToken(tokenBase);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ObtenerUsuarioIdPorToken_SesionSinUsuario_LanzaNotFound()
    {
        var usuarioId = Guid.NewGuid();
        var sesion = new Sesion { Token = tokenBase, UsuarioId = usuarioId, Roles = [new RolVisitante()] };
        mockRepoSesion.Setup(r => r.ObtenerPorToken(tokenBase)).Returns(sesion);

        mockUsuarioServicio.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns((Usuario?)null);
        var servicio = new SesionServicio(mockRepoSesion.Object, Mock.Of<IUsuarioServicio>());

        servicio.ObtenerUsuarioIdPorToken(tokenBase);
    }
}
