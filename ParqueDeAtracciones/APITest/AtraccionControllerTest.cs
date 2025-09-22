using API.Controllers;
using Dominio;
using Microsoft.AspNetCore.Http.HttpResults;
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
    private AtraccionRequest _atraccionRequest = null!;
    private ControllerAtraccion _controllerAtraccion = new ControllerAtraccion(_atraccionMock.Object);
    private AtraccionResponse _atraccionResponse = null!;
    private Atraccion _atraccion = null!;
    private List<AtraccionResponse> _atraccionesResponses = null!;
    private List<Atraccion> _atracciones = null!;
    [TestInitialize]
    public void OnInitialized()
    {
        _atraccionMock = new Mock<IAtraccionServicio>(MockBehavior.Strict);
        _atraccionRequest = new AtraccionRequest { Nombre = "Subi baja supremo", Tipo = "subi baja", Descripcion = "supermo", CapacidadMaxima = 2, EdadMinima = 100, AforoActual = 0};

        _atraccionResponse = new AtraccionResponse()
        {
            Nombre = "Subi baja supremo",
            Tipo = "subi baja",
            Descripcion = "supermo",
            CapacidadMaxima = 2,
            EdadMinima = 100,
            FechaCreado = DateTime.Today,
            AforoActual = 0,
        };
        _controllerAtraccion = new ControllerAtraccion(_atraccionMock.Object);

        _atraccion = new Atraccion();
        _atraccionesResponses = new List<AtraccionResponse>();
        _atracciones = new List<Atraccion>();
    }

    [TestMethod]
    public void AgregarAtraccion_LlamaCorrectamenteAlServicio_EntoncesRetornaCreadoCorrectamente()
    {
        Guid ret = Guid.NewGuid();
        _atraccionMock.Setup(logic => logic.AgregarAtraccion(It.IsAny<Atraccion>())).Returns(ret);
        var controllerResponde = _controllerAtraccion.AgregarAtraccion(_atraccionRequest);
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
    public void ObtenerAtraccionPorID_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        Guid id = Guid.NewGuid();
        _atraccionMock.Setup(logic => logic.ObtenerAtraccion(It.IsAny<Guid>())).Returns(_atraccion);
        var controllerResponde = _controllerAtraccion.ObtenerAtraccion(id);
        var result = controllerResponde as ObjectResult;
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    [TestMethod]
    public void ObtenerAtracciones_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        _atraccionMock.Setup(logic => logic.ObtenerAtracciones()).Returns(_atracciones);
        var controllerResponde = _controllerAtraccion.ObtenerAtracciones();
        var result = controllerResponde as ObjectResult;
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    [TestMethod]
    public void ModificarAtracciones_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        Guid id = Guid.NewGuid();
        _atraccionMock.Setup(s => s.ModificarAtraccion(id, It.IsAny<Atraccion>())).Verifiable();
        var controllerResponde = _controllerAtraccion.ActualizarAtraccion(id, _atraccionRequest);
        Assert.IsInstanceOfType(controllerResponde, typeof(NoContentResult));
    }

    [TestMethod]
    public void ObtenerAforoActualAtraccionPorId_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        var id = Guid.NewGuid();
        _atraccionMock.Setup(s => s.ObtenerAforoActual(id)).Returns(0);

        var response = _controllerAtraccion.ObtenerAforoActual(id);
        var ok = response as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.IsInstanceOfType(ok, typeof(OkObjectResult));
        Assert.AreEqual(0, ok.Value);
        _atraccionMock.Verify(s => s.ObtenerAforoActual(id), Times.Once);
    }

    [TestMethod]
    public void ObtenerCapacidadRestantePorAtraccionPorId_LLamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        var id = Guid.NewGuid();
        _atraccionMock.Setup(s => s.ObtenerCapacidadRestanteActual(id)).Returns(2);
        IActionResult response = _controllerAtraccion.ObtenerCapacidadRestanteActual(id);
        var ok = response as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.IsInstanceOfType(ok, typeof(OkObjectResult));
        Assert.AreEqual(2, ok.Value);
    }

    [TestMethod]
    public void ObtenerIncidenciasDeAtraccionPorID_LLamaCorrectamenteALServicio_EntoncesRetornaCorrectamente()
    {
        var id = Guid.NewGuid();
        _atraccionMock.Setup(s => s.ObtenerCantidadDeIncidencias(id)).Returns(0);
        IActionResult response = _controllerAtraccion.ObtenerCantIncidencias(id);
        var ok = response as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.IsInstanceOfType(ok, typeof(OkObjectResult));
        Assert.AreEqual(0, ok.Value);
    }

    [TestMethod]
    public void AgregarIncidenciaPorID_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        var id = Guid.NewGuid();
        _atraccionMock.Setup(s => s.AgregarIncidenciaPorID(id));

        var resp = _controllerAtraccion.AgregarIncidenciaPorID(id);

        Assert.IsInstanceOfType(resp, typeof(NoContentResult));
    }

    [TestMethod]
    public void EliminarIncidenciaPorID_LlamaCorrectamenteAlSevicio_EntoncesRetornaCorrectamente()
    {
        var id = Guid.NewGuid();

        _atraccionMock.Setup(s => s.EliminarIncidenciaPorID(id));

        var resp = _controllerAtraccion.EliminarIncidenciaPorID(id);

        Assert.IsInstanceOfType(resp, typeof(NoContentResult));
    }

    [TestMethod]
    public void ModificarAforoActual_LlamaCorrectamenteAlServicio_EntoncesRetornaCorrectamente()
    {
        Guid id = Guid.NewGuid();
        _atraccionMock.Setup(s => s.ModificarAforoActual(id, It.IsAny<Atraccion>())).Verifiable();

        var resp = _controllerAtraccion.ModificarAforoAtraccionPorID(id, _atraccionRequest);

        Assert.IsInstanceOfType(resp, typeof(NoContentResult));
        _atraccionMock.Verify(s => s.ModificarAforoActual(id, It.IsAny<Atraccion>()), Times.Once);
    }
}
