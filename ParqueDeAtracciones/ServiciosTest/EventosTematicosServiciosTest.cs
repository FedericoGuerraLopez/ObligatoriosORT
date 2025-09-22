using DataAccess.Repositorios.Interfaces;
using Dominio;
using Modelos.Request;
using Modelos.Response;
using Moq;
using Servicios;

namespace ServiciosTest;

[TestClass]

public class EventosTematicosServiciosTest
{
    private static Mock<IRepoEventoTematico> _eventosTematicosMock = new Mock<IRepoEventoTematico>(MockBehavior.Strict);
    private EventosTematicosRequest _eventosTematicosRequest = null;
    private EventosTematicosServicio _eventosTematicosServicio = null;
    private EventosTematicosResponse _eventosTematicosResponse = null;
    private EventoTematico _eventosTematico = null;
    private List <EventoTematico> _eventosTematicos = null;

    [TestInitialize]
    public void Inicializar()
    {
        _eventosTematicosMock = new Mock<IRepoEventoTematico>(MockBehavior.Strict);
        _eventosTematicosRequest = new EventosTematicosRequest("evento1",DateTime.Now, 3,5,null);
        _eventosTematicosResponse = new EventosTematicosResponse();
        _eventosTematicosServicio = new EventosTematicosServicio(_eventosTematicosMock.Object);
        _eventosTematico = new EventoTematico();
        _eventosTematicos = new List<EventoTematico>();
    }

    [TestMethod]

    public void AgregarEventoTematico_LlamaARepoCorrectamente_SeAgregaCorrectamente()
    {
        var expectedId = Guid.NewGuid();
        _eventosTematicosMock.Setup(r => r.AgregarEventoTematico(_eventosTematico)).Returns(expectedId);
        var id = _eventosTematicosServicio.AgregarEventoTematico(_eventosTematico);
        Assert.AreEqual(expectedId, id);
        _eventosTematicosMock.Verify(r => r.AgregarEventoTematico(It.IsAny<EventoTematico>()), Times.Once);
    }

    [TestMethod]
    public void EliminarEventoTematico_LlamaARepoCorrectamente_SeEliminaCorrectamente()
    {
        var idEliminar = Guid.NewGuid();
        _eventosTematicosMock.Setup(logic => logic.EliminarEventoTematico(idEliminar));
        _eventosTematicosServicio.EliminarEventoTematico(idEliminar);
        _eventosTematicosMock.Verify(r => r.EliminarEventoTematico(idEliminar), Times.Once);
        _eventosTematicosMock.VerifyNoOtherCalls();
    }

    [TestMethod]

    public void ObtenerEventoTematico_LLamaARepo_SeEliminarCorrectamente()
    {
        var id = Guid.NewGuid();
        _eventosTematicosMock.Setup(logic => logic.ObtenerEventoTematico(id)).Returns(_eventosTematico);
        _eventosTematicosServicio.ObtenerEventoTematico(id);
        _eventosTematicosMock.Verify(repo => repo.ObtenerEventoTematico(id), Times.Once);
        _eventosTematicosMock.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ObtenerTodosLosEventosTematicos_LLamaARepoCorrectamente_SeObtienenCorrectamente()
    {
        var idEvento = Guid.NewGuid();
        _eventosTematicosMock.Setup(logic => logic.ObtenerTodosLosEventosTematicos()).Returns(new List<EventoTematico>(){ _eventosTematico });
        var resultado = _eventosTematicosServicio.ObtenerTodosLosEventosTematicos();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual(_eventosTematico.Nombre, resultado.First().Nombre);
        _eventosTematicosMock.Verify(r => r.ObtenerTodosLosEventosTematicos(), Times.Once);
    }

    [TestMethod]
    public void AgregarEventoTematico_CuandoEsNull_TiraExcepcionArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => _eventosTematicosServicio.AgregarEventoTematico(null));
        _eventosTematicosMock.Verify(r => r.AgregarEventoTematico(It.IsAny<EventoTematico>()), Times.Never);
    }

    [TestMethod]
    public void AgregarAtraccion_CuandoElNombreYaEstaEnUso_TiraArgumentException()
    {
        _eventosTematicosMock
            .Setup(r => r.NombreEnUso(_eventosTematico.Nombre))
            .Returns(true);
        var ex = Assert.ThrowsException<ArgumentException>(
            () => _eventosTematicosServicio.AgregarEventoTematico(_eventosTematico)
        );
        _eventosTematicosMock.Verify(r => r.AgregarEventoTematico(It.IsAny<EventoTematico>()), Times.Never);
        _eventosTematicosMock.Verify(r => r.NombreEnUso(_eventosTematico.Nombre), Times.Once);
        _eventosTematicosMock.VerifyNoOtherCalls();
    }

    [TestMethod]

    public void AgregarAtraccion_CuandoElNombreEsVacio_TiraArgumentException()
    {
        _eventosTematico.Nombre = string.Empty;
        Assert.ThrowsException<ArgumentNullException>(
            () => _eventosTematicosServicio.AgregarEventoTematico(_eventosTematico));
        _eventosTematicosMock.Verify(r => r.AgregarEventoTematico(It.IsAny<EventoTematico>()), Times.Never);
    }
}
