using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;
using Servicios.Interfaces;

namespace ServiciosTest;

[TestClass]
public class EventosTematicosServiciosTest
{
    private Mock<IAtraccionServicio> _atraccionServicioMock = null!;
    private EventoTematico _eventosTematico = null!;
    private Mock<IRepoEventoTematico> _eventosTematicosMock = null!;
    private EventosTematicosServicio _eventosTematicosServicio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _eventosTematicosMock = new Mock<IRepoEventoTematico>(MockBehavior.Strict);
        _atraccionServicioMock = new Mock<IAtraccionServicio>(MockBehavior.Strict);
        _eventosTematicosServicio = new EventosTematicosServicio(
            _eventosTematicosMock.Object,
            _atraccionServicioMock.Object);
        _eventosTematico = new EventoTematico();
    }

    [TestMethod]
    public void AgregarEventoTematico_SinAtracciones_SeAgregaCorrectamente()
    {
        var expectedId = Guid.NewGuid();
        _eventosTematicosMock
            .Setup(r => r.NombreEnUso(It.IsAny<string>()))
            .Returns(false);
        _eventosTematicosMock
            .Setup(r => r.AgregarEventoTematico(_eventosTematico))
            .Returns(expectedId);
        Guid id = _eventosTematicosServicio.AgregarEventoTematico(_eventosTematico, null);
        Assert.AreEqual(expectedId, id);
        _eventosTematicosMock.Verify(r => r.NombreEnUso(It.Is<string>(n => n == _eventosTematico.Nombre)), Times.Once);
        _eventosTematicosMock.Verify(r => r.AgregarEventoTematico(_eventosTematico), Times.Once);
        _eventosTematicosMock.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void AgregarEventoTematico_ConAtraccionesValidas_SeAgregaCorrectamente()
    {
        var expectedId = Guid.NewGuid();
        var atraccionId1 = Guid.NewGuid();
        var atraccionId2 = Guid.NewGuid();
        var atraccionesIds = new List<Guid> { atraccionId1, atraccionId2 };
        var atraccion1 = new Atraccion("Montaña Rusa", "Montaña rusa", 12, 0, 50, "Emocionante");
        var atraccion2 = new Atraccion("Simulador", "Simulador", 10, 0, 30, "Virtual");
        _eventosTematicosMock.Setup(r => r.NombreEnUso(_eventosTematico.Nombre)).Returns(false);
        _atraccionServicioMock.Setup(s => s.ObtenerAtraccion(atraccionId1)).Returns(atraccion1);
        _atraccionServicioMock.Setup(s => s.ObtenerAtraccion(atraccionId2)).Returns(atraccion2);
        _eventosTematicosMock.Setup(r => r.AgregarEventoTematico(_eventosTematico)).Returns(expectedId);
        Guid id = _eventosTematicosServicio.AgregarEventoTematico(_eventosTematico, atraccionesIds);
        Assert.AreEqual(expectedId, id);
        Assert.AreEqual(2, _eventosTematico.Atracciones.Count);
        _atraccionServicioMock.Verify(s => s.ObtenerAtraccion(atraccionId1), Times.Once);
        _atraccionServicioMock.Verify(s => s.ObtenerAtraccion(atraccionId2), Times.Once);
    }

    [TestMethod]
    public void AgregarEventoTematico_ConAtraccionInexistente_LanzaExcepcion()
    {
        var atraccionIdInexistente = Guid.NewGuid();
        var atraccionesIds = new List<Guid> { atraccionIdInexistente };
        _eventosTematicosMock.Setup(r => r.NombreEnUso(_eventosTematico.Nombre)).Returns(false);
        _atraccionServicioMock.Setup(s => s.ObtenerAtraccion(atraccionIdInexistente))
            .Throws(new KeyNotFoundException());
        InvalidOperationException? excepcion = Assert.ThrowsException<InvalidOperationException>(() =>
            _eventosTematicosServicio.AgregarEventoTematico(_eventosTematico, atraccionesIds));
        Assert.IsTrue(excepcion.Message.Contains("no existe en el sistema"));
        _eventosTematicosMock.Verify(r => r.AgregarEventoTematico(It.IsAny<EventoTematico>()), Times.Never);
    }

    [TestMethod]
    public void AgregarEventoTematico_CuandoEsNull_TiraExcepcionArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => _eventosTematicosServicio.AgregarEventoTematico(null!, null));
        _eventosTematicosMock.Verify(r => r.AgregarEventoTematico(It.IsAny<EventoTematico>()), Times.Never);
    }

    [TestMethod]
    public void AgregarEventoTematico_CuandoElNombreYaEstaEnUso_TiraArgumentException()
    {
        _eventosTematicosMock.Setup(r => r.NombreEnUso(_eventosTematico.Nombre)).Returns(true);
        Assert.ThrowsException<ArgumentException>(() =>
            _eventosTematicosServicio.AgregarEventoTematico(_eventosTematico, null));
        _eventosTematicosMock.Verify(r => r.AgregarEventoTematico(It.IsAny<EventoTematico>()), Times.Never);
        _eventosTematicosMock.Verify(r => r.NombreEnUso(_eventosTematico.Nombre), Times.Once);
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
    public void ObtenerEventoTematico_LLamaARepo_SeObtieneCorrectamente()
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
        List<EventoTematico> resultado = _eventosTematicosServicio.ObtenerTodosLosEventosTematicos();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual(_eventosTematico.Nombre, resultado.First().Nombre);
        _eventosTematicosMock.Verify(r => r.ObtenerTodosLosEventosTematicos(), Times.Once);
    }

    [TestMethod]
    public void DecrementarAforoEvento_CuandoEventoTieneAforo_EntoncesDecrementaCorrectamente()
    {
        Guid id = _eventosTematico.Id;
        _eventosTematicosMock.Setup(r => r.ObtenerEventoTematico(id)).Returns(_eventosTematico);
        _eventosTematicosMock.Setup(r => r.DecrementarAforoEvento(id))
            .Callback(_eventosTematico.ReducirAforo);
        _eventosTematicosServicio.DecrementarAforoEvento(id);
        Assert.AreEqual(0, _eventosTematico.Aforo);
        _eventosTematicosMock.Verify(r => r.ObtenerEventoTematico(id), Times.Once);
        _eventosTematicosMock.Verify(r => r.DecrementarAforoEvento(id), Times.Once);
    }
}
