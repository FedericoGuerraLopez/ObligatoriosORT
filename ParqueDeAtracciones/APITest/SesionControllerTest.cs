// APITest/SesionControllerTest.cs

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
        var req = new UsuarioLoginRequest { Correo = "ana@x.com", Contrasena = "Passw0rd!" };

        var sesion = new Sesion
        {
            UsuarioId = Guid.NewGuid(),
            Token = Guid.NewGuid(),
            RolPrincipal = new RolAdministrador()
        };

        var svc = new Mock<ISesionServicio>(MockBehavior.Strict);
        svc.Setup(s => s.Autenticar(req.Correo, req.Contrasena)).Returns(sesion);

        var controller = new SesionController(svc.Object);

        // Act
        var result = controller.Login(req) as OkObjectResult;

        // Assert
        Assert.IsNotNull(result);
        var body = result.Value as LoginResponse;
        Assert.AreEqual(sesion.UsuarioId, body!.UsuarioId);
        Assert.AreEqual(sesion.Token, body.SessionString);
        Assert.AreEqual(sesion.RolPrincipal.Nombre, body.RolPrincipal);

        svc.VerifyAll();
    }

    [TestMethod]
    public void Logout_DevuelveNoContent()
    {
        var svc = new Mock<ISesionServicio>(MockBehavior.Strict);
        var controller = new SesionController(svc.Object);

        var sesionid = Guid.NewGuid();
        svc.Setup(s => s.Logout(sesionid));

        var result = controller.Logout(sesionid) as NoContentResult;

        Assert.IsNotNull(result);
        svc.VerifyAll();
    }
}
