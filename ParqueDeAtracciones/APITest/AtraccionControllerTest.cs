
using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Moq;
using Moq.Behaviors;
using Servicios;

namespace APITest;

[TestClass]
public class AtraccionControllerTest
{
    private static Mock<IAtraccionServicio> _atraccionMock = new Mock<IAtraccionServicio>(MockBehavior.Strict);
    private AtraccionRequest _atraccion = null;
    private ControllerAtraccion _controllerAtraccion = new ControllerAtraccion(_atraccionMock.Object);
    private AtraccionResponse _atraccionResponse = null;

    [TestInitialize]
    public void OnInitialized()
    {
        _atraccionMock = new Mock<IAtraccionServicio>(MockBehavior.Strict);
        _atraccion = new AtraccionRequest(){Nombre = "Subi baja supremo", Tipo = "subi baja", Descripcion = "supermo", CapacidadMaxima = 2, EdadMinima = 100 };

        _atraccionResponse = new AtraccionResponse()
        {
            Nombre = "Subi baja supremo",
            Tipo = "subi baja",
            Descripcion = "supermo",
            CapacidadMaxima = 2,
            EdadMinima = 100,
            FechaCreado = DateTime.Today,
        };
        _controllerAtraccion = new ControllerAtraccion(_atraccionMock.Object);
    }

    [TestMethod]
    public void AgregarAtraccion_LlamaCorrectamenteAlServicio_EntoncesRetornaCreadoCorrectamente()
    {
        Guid ret = Guid.NewGuid();
        _atraccionMock.Setup(logic => logic.AgregarAtraccion(It.IsAny<AtraccionRequest>())).Returns(ret);
        var controllerResponde = _controllerAtraccion.AgregarAtraccion(_atraccion);
        var result = controllerResponde as ObjectResult;
        Assert.IsInstanceOfType(result, typeof(CreatedResult));
    }

    [TestMethod]
    public void EliminarAtraccion_LlamaCorrectamenteAlServicio_EntoncesRetornaEliminadoCorrectamente()
    {
        Guid borrar = Guid.NewGuid();
        _atraccionMock.Setup(s => s.EliminarAtraccion(borrar));
        var resp = _controllerAtraccion.EliminarAtraccion(borrar);
        Assert.IsInstanceOfType(resp, typeof(NoContentResult));
    }

    [TestMethod]
    public void ObtenerAtraccion_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        _atraccionMock.Setup(logic => logic.ObtenerAtraccion(It.IsAny<AtraccionRequest>())).Returns(_atraccionResponse);
        var controllerResponde = _controllerAtraccion.ObtenerAtraccion(_atraccion);
        var result = controllerResponde as ObjectResult;
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }
}
