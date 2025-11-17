using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Modelos.Response;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;

[TestClass]
public class IncidenciaControllerTest
{
    private Incidencia _incidencia = null!;
    private IncidenciaController _incidenciaController = null!;
    private IncidenciaRequest _incidenciaRequest = null!;
    private Mock<IIncidenciaServicio> _incidenciaServicioMock = null!;
    private readonly DateTime horario = new DateTime(2025, 11, 10, 8, 0, 0);

    [TestInitialize]
    public void OnTestInitialize()
    {
        _incidenciaServicioMock = new Mock<IIncidenciaServicio>(MockBehavior.Strict);
        _incidenciaController = new IncidenciaController(_incidenciaServicioMock.Object);
        _incidenciaRequest = new IncidenciaRequest("Mantenimiento preventivo", "Revisión mensual de sistemas", 120,
            horario, Guid.NewGuid());
        _incidencia = new Incidencia("Test", "Descripción test", 60, new DateTime(2025, 11, 5, 10, 0, 0),
            Guid.NewGuid());
    }

    [TestMethod]
    public void CrearIncidencia_CuandoSeInvoca_EntoncesRetornaCreated()
    {
        var idEsperado = Guid.NewGuid();
        _incidenciaServicioMock.Setup(s => s.CrearIncidencia(It.IsAny<Incidencia>())).Returns(idEsperado);

        IActionResult resultado = _incidenciaController.CrearIncidencia(_incidenciaRequest);

        Assert.IsInstanceOfType(resultado, typeof(CreatedResult));
        Assert.AreEqual(idEsperado, ((CreatedResult)resultado).Value);
        _incidenciaServicioMock.Verify(s => s.CrearIncidencia(It.IsAny<Incidencia>()), Times.Once);
    }

    [TestMethod]
    public void EliminarIncidencia_CuandoSeInvoca_EntoncesRetornaNoContent()
    {
        var idIncidencia = Guid.NewGuid();
        _incidenciaServicioMock.Setup(s => s.EliminarIncidencia(idIncidencia));

        IActionResult resultado = _incidenciaController.EliminarIncidencia(idIncidencia);

        Assert.IsInstanceOfType(resultado, typeof(NoContentResult));
        _incidenciaServicioMock.Verify(s => s.EliminarIncidencia(idIncidencia), Times.Once);
    }

    [TestMethod]
    public void ObtenerIncidencia_CuandoSeInvoca_EntoncesRetornaOkConIncidenciaResponse()
    {
        var idIncidencia = Guid.NewGuid();
        _incidenciaServicioMock.Setup(s => s.ObtenerIncidencia(idIncidencia)).Returns(_incidencia);

        IActionResult resultado = _incidenciaController.ObtenerIncidencia(idIncidencia);
        var okResult = (OkObjectResult)resultado;

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        Assert.IsNotNull(okResult.Value);
        _incidenciaServicioMock.Verify(s => s.ObtenerIncidencia(idIncidencia), Times.Once);
    }

    [TestMethod]
    public void ObtenerIncidencias_CuandoHayIncidencias_EntoncesRetornaOkConLista()
    {
        var listaIncidencias = new List<Incidencia> { _incidencia };
        _incidenciaServicioMock.Setup(s => s.ObtenerIncidencias()).Returns(listaIncidencias);

        IActionResult resultado = _incidenciaController.ObtenerIncidencias();
        var okResult = (OkObjectResult)resultado;

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        Assert.IsNotNull(okResult.Value);
        _incidenciaServicioMock.Verify(s => s.ObtenerIncidencias(), Times.Once);
    }

    [TestMethod]
    public void ObtenerIncidencias_CuandoNoHayIncidencias_EntoncesRetornaListaVacia()
    {
        _incidenciaServicioMock.Setup(s => s.ObtenerIncidencias()).Returns([]);

        IActionResult resultado = _incidenciaController.ObtenerIncidencias();
        var okResult = (OkObjectResult)resultado;
        var lista = okResult.Value as List<IncidenciaResponse>;

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        Assert.IsNotNull(lista);
        Assert.AreEqual(0, lista.Count);
        _incidenciaServicioMock.Verify(s => s.ObtenerIncidencias(), Times.Once);
    }
}
