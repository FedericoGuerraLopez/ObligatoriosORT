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
        // arrange: usuario válido con rol
        var u = new Usuario("Ana", "Perez", "ana@x.com", "Passw0rd!");
        u.AgregarRol(new RolAdministrador());

        var repoUsuario = new Mock<IRepoUsuario>(MockBehavior.Strict);
        repoUsuario.Setup(r => r.ObtenerUsuarios()).Returns(new List<Usuario> { u });

        var repoSesion = new Mock<IRepoSesion>(MockBehavior.Strict);
        repoSesion
            .Setup(r => r.Crear(It.Is<Sesion>(s => s.UsuarioId == u.Nfc && s.RolPrincipal.Nombre == "Administrador")));

        var svc = new SesionServicio(repoUsuario.Object, repoSesion.Object);

        // act
        LoginResponse resp = svc.Autenticar("ana@x.com","Passw0rd!");

        // assert
        Assert.AreEqual(u.Nfc, resp.UsuarioId);
        Assert.AreEqual("Administrador", resp.RolPrincipal);
        Assert.AreNotEqual(Guid.Empty, resp.SessionString);

        repoUsuario.VerifyAll();
        repoSesion.VerifyAll();
    }
}
