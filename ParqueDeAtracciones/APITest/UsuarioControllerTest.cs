using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;

[TestClass]
public class UsuarioControllerTest
{
    private UsuarioController _controllerUsuario = null!;
    private RolRequest _rolRequest = null!;
    private List<RolRequest> _rolRequests = null!;
    private Usuario _usuario = null!;
    private UsuarioRequest _usuarioRequest = null!;
    private Mock<IUsuarioServicio> _usuarioServicioMock = null!;
    private Mock<IVisitaServicio> _visitaServicioMock = null!;

    [TestInitialize]
    public void OnInitialize()
    {
        _usuarioServicioMock = new Mock<IUsuarioServicio>(MockBehavior.Strict);
        _visitaServicioMock = new Mock<IVisitaServicio>(MockBehavior.Strict);
        _controllerUsuario = new UsuarioController(_usuarioServicioMock.Object, _visitaServicioMock.Object);
        _rolRequest = new RolRequest("RolAdministrador", null, null);
        _rolRequests = [_rolRequest];
        var ticketsIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        _usuarioRequest = new UsuarioRequest(
            "Hugo",
            "Silvera",
            "hugosilvera9@gmail.com",
            "Goleador123!",
            _rolRequests,
            ticketsIds);
        _usuario = new Usuario();
    }

    [TestMethod]
    public void AgregarUsuario_LlamaCorrectamenteAlServicio_EntoncesRetornaCreated()
    {
        var idUsuarioRetorno = Guid.NewGuid();
        _usuarioServicioMock.Setup(metodoInterfaz =>
                metodoInterfaz.CrearUsuario(It.IsAny<Usuario>(), It.IsAny<List<Guid>?>()))
            .Returns(idUsuarioRetorno);
        IActionResult respuestaController = _controllerUsuario.CrearUsuario(_usuarioRequest);
        _usuarioServicioMock.Verify(u => u.CrearUsuario(It.IsAny<Usuario>(), It.IsAny<List<Guid>?>()), Times.Once);
        Assert.IsInstanceOfType(respuestaController, typeof(CreatedResult));
        Assert.AreEqual(idUsuarioRetorno, ((CreatedResult)respuestaController).Value);
    }

    [TestMethod]
    public void ModificarUsuario_LlamaCorrectamenteAlServicio_EntoncesLoModificaCorrectamente()
    {
        var idUsuarioModificar = Guid.NewGuid();
        _usuarioServicioMock.Setup(metodoInterfaz =>
            metodoInterfaz.ModificarUsuario(idUsuarioModificar, It.IsAny<Usuario>()));
        IActionResult respuestaController = _controllerUsuario.ModificarUsuario(idUsuarioModificar, _usuarioRequest);
        Assert.IsInstanceOfType(respuestaController, typeof(NoContentResult));
        _usuarioServicioMock.Verify(u => u.ModificarUsuario(idUsuarioModificar, It.IsAny<Usuario>()), Times.Once);
    }

    [TestMethod]
    public void ObtenerUsuarioPorID_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        var idUsuarioRetorno = Guid.NewGuid();
        _usuarioServicioMock.Setup(metodoInterfaz => metodoInterfaz.ObtenerUsuarioPorID(idUsuarioRetorno))
            .Returns(_usuario);
        IActionResult respuestaController = _controllerUsuario.ObtenerUsuario(idUsuarioRetorno);
        Assert.IsInstanceOfType(respuestaController, typeof(OkObjectResult));
        _usuarioServicioMock.Verify(u => u.ObtenerUsuarioPorID(idUsuarioRetorno), Times.Once);
    }

    [TestMethod]
    public void ObtenerUsuarios_LlamaCorrectamenteAlServicio_EntoncesRetornaLosUsuariosCorrectamente()
    {
        _usuarioServicioMock.Setup(metodoInterfaz => metodoInterfaz.ObtenerUsuarios()).Returns([_usuario]);
        IActionResult respuestaController = _controllerUsuario.ObtenerUsuarios();
        Assert.IsInstanceOfType(respuestaController, typeof(OkObjectResult));
        _usuarioServicioMock.Verify(u => u.ObtenerUsuarios(), Times.Once);
    }

    [TestMethod]
    public void ObtenerVisitasDeUsuario_LlamaCorrectamenteAlServicio_EntoncesRetornaOk()
    {
        var idUsuario = Guid.NewGuid();
        _visitaServicioMock.Setup(s => s.ObtenerVisitasPorUsuario(idUsuario))
            .Returns([new Visita(), new Visita()]);
        IActionResult response = _controllerUsuario.ObtenerVisitasDeUsuario(idUsuario);
        Assert.IsInstanceOfType(response, typeof(OkObjectResult));
        _visitaServicioMock.Verify(s => s.ObtenerVisitasPorUsuario(idUsuario), Times.Once);
    }

    [TestMethod]
    public void ObtenerTop10VisitantesDelDia_LlamaCorrectamenteAlServicio_RetornaOk()
    {
        var listaUsuarios = new List<Usuario>();
        _usuarioServicioMock.Setup(s => s.ObtenerTop10VisitantesDelDia()).Returns(listaUsuarios);

        IActionResult response = _controllerUsuario.ObtenerTop10VisitantesDelDia();

        Assert.IsInstanceOfType(response, typeof(OkObjectResult));
        _usuarioServicioMock.Verify(s => s.ObtenerTop10VisitantesDelDia(), Times.Once);
    }

    [TestMethod]
    public void RegistrarVisitante_ConUsuarioRequestVisitante_LlamaCrearUsuarioYRetornaCreated()
    {
        var rolVisitante = new RolRequest("RolVisitante", new DateTime(2000, 5, 10), "VIP");
        var req = new UsuarioRequest(
            "Ana",
            "García",
            "ana@example.com",
            "ClaveFuerte1!",
            new List<RolRequest> { rolVisitante },
            null
        );

        var idEsperado = Guid.NewGuid();

        _usuarioServicioMock
            .Setup(s => s.CrearUsuario(
                It.Is<Usuario>(u => u.Nombre == "Ana"
                                    && u.Apellido == "García"
                                    && u.Correo == "ana@example.com"
                                    && u.Roles.Count == 1
                                    && u.Roles.First() is RolVisitante),
                It.IsAny<List<Guid>?>()))
            .Returns(idEsperado);

        IActionResult respuesta = _controllerUsuario.RegistrarVisitante(req);

        _usuarioServicioMock.Verify(s => s.CrearUsuario(It.IsAny<Usuario>(), It.IsAny<List<Guid>?>()), Times.Once);
        Assert.IsInstanceOfType(respuesta, typeof(CreatedResult));
        Assert.AreEqual(idEsperado, ((CreatedResult)respuesta).Value);
    }
}
