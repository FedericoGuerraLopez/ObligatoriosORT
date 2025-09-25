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
    private Mock<IUsuarioServicio> _usuarioServicioMock = null!;
    private UsuarioController _controllerUsuario = null!;

    [TestInitialize]
    public void OnInitialize()
    {
        _usuarioServicioMock = new Mock<IUsuarioServicio>(MockBehavior.Strict);
        _controllerUsuario = new UsuarioController(_usuarioServicioMock.Object);
    }

    [TestMethod]
    public void AgregarUsuario_LlamaCorrectamenteAlServicio_EntoncesRetornaCreated()
    {
        throw new NotImplementedException();
    }
}
