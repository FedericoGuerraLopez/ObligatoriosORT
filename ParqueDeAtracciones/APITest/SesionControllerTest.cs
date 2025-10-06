using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;

[TestClass]
public class SesionControllerTest
{
    [TestMethod]
    public void Login_DevuelveOkConLoginResponse()
    {
        // Arrange
        var req = new UsuarioLoginRequest { Correo = "ana@x.com", Contrasena = "Passw0rd!" };

        var sesion = new Sesion
        {
            UsuarioId = Guid.NewGuid(),
            Token = Guid.NewGuid(),
            Roles = new List<Rol> { new RolAdministrador(), new RolVisitante() }
        };

        var svc = new Mock<ISesionServicio>(MockBehavior.Strict);
        svc.Setup(s => s.Autenticar(req.Correo, req.Contrasena)).Returns(sesion);

        var controller = new SesionController(svc.Object);

        // Act
        var result = controller.Login(req) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        var body = result.Value as LoginResponse;
        Assert.IsNotNull(body);
        Assert.AreEqual(sesion.UsuarioId, body!.UsuarioId);
        Assert.AreEqual(sesion.Token, body.SessionString);

        // Verifica lista de roles
        Assert.IsNotNull(body.Roles);
        Assert.AreEqual(2, body.Roles.Count);
        CollectionAssert.Contains(body.Roles, "RolAdministrador");
        CollectionAssert.Contains(body.Roles, "RolVisitante");

        svc.VerifyAll();
    }

    [TestMethod]
    public void Logout_DevuelveNoContent()
    {
        // Arrange
        var svc = new Mock<ISesionServicio>(MockBehavior.Strict);
        var controller = new SesionController(svc.Object);

        var sesionid = Guid.NewGuid();
        svc.Setup(s => s.Logout(sesionid));

        // Act
        var result = controller.Logout(sesionid) as NoContentResult;

        // Assert
        Assert.IsNotNull(result);
        svc.VerifyAll();
    }
}
