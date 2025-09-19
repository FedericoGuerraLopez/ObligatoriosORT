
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

    [TestInitialize]
    public void OnInitialized()
    {
        _atraccionMock = new Mock<IAtraccionServicio>(MockBehavior.Strict);
        _atraccion = new AtraccionRequest(){Nombre = "Subi baja supremo", Tipo = "subi baja", Descripcion = "supermo", CapacidadMaxima = 2, EdadMinima = 100 };

        AtraccionResponse _atraccionResponse = new AtraccionResponse()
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
}
