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
    private SesionController _controller = null!;
    private Mock<ISesionServicio> _servicio = null!;
    private Sesion _sesion = null!;
    [TestInitialize]
    public void OnInitialized()
    {
        _servicio = new Mock<ISesionServicio>(MockBehavior.Strict);
        _controller = new SesionController(_servicio.Object);

        _sesion = new Sesion
        {
            UsuarioId = Guid.NewGuid(),
            Token = Guid.NewGuid(),
            Roles = [new RolAdministrador(), new RolVisitante()]
        };
    }

    [TestMethod]
    public void Login_DevuelveOkConLoginResponse()
    {
        var request = new UsuarioLoginRequest { Correo = "ana@x.com", Contrasena = "Passw0rd!" };
        _servicio.Setup(s => s.Autenticar(request.Correo, request.Contrasena)).Returns(_sesion);

        var result = _controller.Login(request) as OkObjectResult;

        Assert.IsNotNull(result);
        var body = result.Value as LoginResponse;
        Assert.IsNotNull(body);
        Assert.AreEqual(_sesion.UsuarioId, body.UsuarioId);
        Assert.AreEqual(_sesion.Token, body.SessionString);
        Assert.IsNotNull(body.Roles);
        Assert.AreEqual(2, body.Roles.Count);
        CollectionAssert.Contains(body.Roles, "RolAdministrador");
        CollectionAssert.Contains(body.Roles, "RolVisitante");
        _servicio.VerifyAll();
    }

    [TestMethod]
    public void Logout_DevuelveNoContent()
    {
        var sesionId = Guid.NewGuid();
        _servicio.Setup(s => s.Logout(sesionId));

        var result = _controller.Logout(sesionId) as NoContentResult;

        Assert.IsNotNull(result);
        _servicio.VerifyAll();
    }
}
