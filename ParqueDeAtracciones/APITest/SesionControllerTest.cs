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
        var request = new UsuarioLoginRequest { Correo = "ana@x.com", Contrasena = "Passw0rd!" };
        var sesion = new Sesion
        {
            UsuarioId = Guid.NewGuid(),
            Token = Guid.NewGuid(),
            Roles = [new RolAdministrador(), new RolVisitante()]
        };
        var servicio = new Mock<ISesionServicio>(MockBehavior.Strict);
        servicio.Setup(s => s.Autenticar(request.Correo, request.Contrasena)).Returns(sesion);
        var controller = new SesionController(servicio.Object);

        var result = controller.Login(request) as OkObjectResult;

        Assert.IsNotNull(result);
        var body = result.Value as LoginResponse;
        Assert.IsNotNull(body);
        Assert.AreEqual(sesion.UsuarioId, body!.UsuarioId);
        Assert.AreEqual(sesion.Token, body.SessionString);
        Assert.IsNotNull(body.Roles);
        Assert.AreEqual(2, body.Roles.Count);
        CollectionAssert.Contains(body.Roles, "RolAdministrador");
        CollectionAssert.Contains(body.Roles, "RolVisitante");
        servicio.VerifyAll();
    }

    [TestMethod]
    public void Logout_DevuelveNoContent()
    {
        var servicio = new Mock<ISesionServicio>(MockBehavior.Strict);
        var controller = new SesionController(servicio.Object);
        var sesionId = Guid.NewGuid();
        servicio.Setup(s => s.Logout(sesionId));

        var result = controller.Logout(sesionId) as NoContentResult;

        Assert.IsNotNull(result);
        servicio.VerifyAll();
    }
}
