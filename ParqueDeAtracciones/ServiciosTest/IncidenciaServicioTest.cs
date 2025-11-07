using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;

namespace ServiciosTest;

[TestClass]
public class IncidenciaServicioTest
{
    private Incidencia _incidencia = null!;
    private Mock<IRepoIncidencia> _incidenciaRepoMock = null!;
    private IncidenciaServicio _incidenciaServicio = null!;

    [TestInitialize]
    public void OnTestInitialize()
    {
        _incidenciaRepoMock = new Mock<IRepoIncidencia>(MockBehavior.Strict);
        _incidenciaServicio = new IncidenciaServicio(_incidenciaRepoMock.Object);
        _incidencia = new Incidencia("Mantenimiento", "Descripción test", 120,
            new DateTime(2025, 11, 5, 10, 0, 0), Guid.NewGuid());
    }

    [TestMethod]
    public void CrearIncidencia_CuandoIncidenciaEsValida_EntoncesRetornaGuidCorrectamente()
    {
        var idEsperado = Guid.NewGuid();
        _incidenciaRepoMock.Setup(r => r.CrearIncidencia(_incidencia)).Returns(idEsperado);
        Guid idRetorno = _incidenciaServicio.CrearIncidencia(_incidencia);
        Assert.AreEqual(idEsperado, idRetorno);
        _incidenciaRepoMock.Verify(r => r.CrearIncidencia(_incidencia), Times.Once);
    }

    [TestMethod]
    public void CrearIncidencia_CuandoIncidenciaEsNull_EntoncesLanzaExcepcion()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _incidenciaServicio.CrearIncidencia(null!));
    }

    [TestMethod]
    public void EliminarIncidencia_CuandoIncidenciaExiste_EntoncesEliminaCorrectamente()
    {
        var idIncidencia = Guid.NewGuid();
        _incidenciaRepoMock.Setup(r => r.ExisteIncidencia(idIncidencia)).Returns(true);
        _incidenciaRepoMock.Setup(r => r.EliminarIncidencia(idIncidencia));
        _incidenciaServicio.EliminarIncidencia(idIncidencia);
        _incidenciaRepoMock.Verify(r => r.ExisteIncidencia(idIncidencia), Times.Once);
        _incidenciaRepoMock.Verify(r => r.EliminarIncidencia(idIncidencia), Times.Once);
    }

    [TestMethod]
    public void EliminarIncidencia_CuandoIncidenciaNoExiste_EntoncesLanzaExcepcion()
    {
        var idIncidencia = Guid.NewGuid();
        _incidenciaRepoMock.Setup(r => r.ExisteIncidencia(idIncidencia)).Returns(false);
        Assert.ThrowsException<KeyNotFoundException>(() => _incidenciaServicio.EliminarIncidencia(idIncidencia));
        _incidenciaRepoMock.Verify(r => r.ExisteIncidencia(idIncidencia), Times.Once);
        _incidenciaRepoMock.Verify(r => r.EliminarIncidencia(It.IsAny<Guid>()), Times.Never);
    }

    [TestMethod]
    public void ObtenerIncidencia_CuandoIncidenciaExiste_EntoncesRetornaIncidencia()
    {
        var idIncidencia = Guid.NewGuid();
        _incidenciaRepoMock.Setup(r => r.ExisteIncidencia(idIncidencia)).Returns(true);
        _incidenciaRepoMock.Setup(r => r.ObtenerIncidencia(idIncidencia)).Returns(_incidencia);
        Incidencia incidenciaRecibida = _incidenciaServicio.ObtenerIncidencia(idIncidencia);
        Assert.AreEqual(_incidencia, incidenciaRecibida);
        _incidenciaRepoMock.Verify(r => r.ExisteIncidencia(idIncidencia), Times.Once);
        _incidenciaRepoMock.Verify(r => r.ObtenerIncidencia(idIncidencia), Times.Once);
    }

    [TestMethod]
    public void ObtenerIncidencia_CuandoIncidenciaNoExiste_EntoncesLanzaExcepcion()
    {
        var idIncidencia = Guid.NewGuid();
        _incidenciaRepoMock.Setup(r => r.ExisteIncidencia(idIncidencia)).Returns(false);
        Assert.ThrowsException<KeyNotFoundException>(() => _incidenciaServicio.ObtenerIncidencia(idIncidencia));
        _incidenciaRepoMock.Verify(r => r.ExisteIncidencia(idIncidencia), Times.Once);
        _incidenciaRepoMock.Verify(r => r.ObtenerIncidencia(It.IsAny<Guid>()), Times.Never);
    }

    [TestMethod]
    public void ObtenerIncidencias_CuandoHayIncidencias_EntoncesRetornaLista()
    {
        var listaEsperada = new List<Incidencia> { _incidencia };
        _incidenciaRepoMock.Setup(metodoRepo => metodoRepo.ObtenerIncidencias()).Returns(listaEsperada);
        List<Incidencia> listaRetorno = _incidenciaServicio.ObtenerIncidencias();
        _incidenciaRepoMock.Verify(metodoRepo => metodoRepo.ObtenerIncidencias(), Times.Once);
        CollectionAssert.AreEqual(listaEsperada, listaRetorno);
    }

    [TestMethod]
    public void ObtenerIncidencias_CuandoNoHayIncidencias_EntoncesRetornaListaVacia()
    {
        _incidenciaRepoMock.Setup(metodoRepo => metodoRepo.ObtenerIncidencias()).Returns([]);
        List<Incidencia> listaRetorno = _incidenciaServicio.ObtenerIncidencias();
        _incidenciaRepoMock.Verify(metodoRepo => metodoRepo.ObtenerIncidencias(), Times.Once);
        Assert.AreEqual(0, listaRetorno.Count);
    }
}
