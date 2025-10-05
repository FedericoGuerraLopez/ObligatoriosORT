using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;

namespace ServiciosTest;

[TestClass]
public class EventosTematicosServiciosTest
{
    private static Mock<IRepoEventoTematico> _eventosTematicosMock = new(MockBehavior.Strict);
    private EventoTematico _eventosTematico = null!;
    private EventosTematicosServicio _eventosTematicosServicio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _eventosTematicosMock = new Mock<IRepoEventoTematico>(MockBehavior.Strict);

        _eventosTematicosServicio = new EventosTematicosServicio(_eventosTematicosMock.Object);
        _eventosTematico = new EventoTematico();
    }

    [TestMethod]
    public void AgregarEventoTematico_LlamaARepoCorrectamente_SeAgregaCorrectamente()
    {
        var expectedId = Guid.NewGuid();

        _eventosTematicosMock
            .Setup(r => r.NombreEnUso(It.IsAny<string>()))
            .Returns(false);

        _eventosTematicosMock
            .Setup(r => r.AgregarEventoTematico(_eventosTematico))
            .Returns(expectedId);

        Guid id = _eventosTematicosServicio.AgregarEventoTematico(_eventosTematico);

        Assert.AreEqual(expectedId, id);
        _eventosTematicosMock.Verify(r => r.NombreEnUso(It.Is<string>(n => n == _eventosTematico.Nombre)), Times.Once);
        _eventosTematicosMock.Verify(r => r.AgregarEventoTematico(It.Is<EventoTematico>(e => e == _eventosTematico)),
            Times.Once);
        _eventosTematicosMock.VerifyNoOtherCalls();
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
        _eventosTematicosMock.Setup(logic => logic.ObtenerTodosLosEventosTematicos()).Returns([_eventosTematico]);
        List<EventoTematico>? resultado = _eventosTematicosServicio.ObtenerTodosLosEventosTematicos();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual(_eventosTematico.Nombre, resultado.First().Nombre);
        _eventosTematicosMock.Verify(r => r.ObtenerTodosLosEventosTematicos(), Times.Once);
    }

    [TestMethod]
    public void AgregarEventoTematico_CuandoEsNull_TiraExcepcionArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _eventosTematicosServicio.AgregarEventoTematico(null!));
        _eventosTematicosMock.Verify(r => r.AgregarEventoTematico(It.IsAny<EventoTematico>()), Times.Never);
    }

    [TestMethod]
    public void AgregarAtraccion_CuandoElNombreYaEstaEnUso_TiraArgumentException()
    {
        _eventosTematicosMock
            .Setup(r => r.NombreEnUso(_eventosTematico.Nombre))
            .Returns(true);
        ArgumentException? unused = Assert.ThrowsException<ArgumentException>(() =>
            _eventosTematicosServicio.AgregarEventoTematico(_eventosTematico));
        _eventosTematicosMock.Verify(r => r.AgregarEventoTematico(It.IsAny<EventoTematico>()), Times.Never);
        _eventosTematicosMock.Verify(r => r.NombreEnUso(_eventosTematico.Nombre), Times.Once);
        _eventosTematicosMock.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void DecrementarAforoEvento_CuandoEventoTieneAforo_EntoncesDecrementaCorrectamente()
    {
        Guid id = _eventosTematico.Id;
        _eventosTematicosMock.Setup(r => r.DecrementarAforoEvento(id));
        _eventosTematicosMock.Setup(r => r.ObtenerEventoTematico(id)).Returns(_eventosTematico);
        _eventosTematicosServicio.DecrementarAforoEvento(id);
        Assert.AreEqual(0, _eventosTematico.Aforo);
    }
}
