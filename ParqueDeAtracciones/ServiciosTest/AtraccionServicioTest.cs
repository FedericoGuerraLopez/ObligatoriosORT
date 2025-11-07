using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;
using Servicios.Interfaces;

namespace ServiciosTest;

[TestClass]
public class AtraccionServicioTest
{
    private static Mock<IRepoAtraccion> _atraccionRepositorio = null!;
    private Atraccion _atraccion = null!;
    private AtraccionServicio _atraccionServicio = null!;
    private Mock<IFechaHoraServicio> _fechaHoraServicioMock = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _atraccionRepositorio = new Mock<IRepoAtraccion>(MockBehavior.Strict);
        _fechaHoraServicioMock = new Mock<IFechaHoraServicio>(MockBehavior.Strict);
        _atraccionServicio = new AtraccionServicio(_atraccionRepositorio.Object, _fechaHoraServicioMock.Object);
        _atraccion = new Atraccion();
    }

    [TestMethod]
    public void AgregarAtraccion_LlamaAlRepositorioCorrectamente_EntoncesRetornaAtraccionCorrespondiente()
    {
        var expectedId = Guid.NewGuid();
        _atraccionRepositorio.Setup(r => r.NombreEnUso(_atraccion.Nombre!)).Returns(false);
        _atraccionRepositorio.Setup(r => r.AgregarAtraccion(_atraccion)).Returns(expectedId);
        Guid id = _atraccionServicio.AgregarAtraccion(_atraccion);
        Assert.AreEqual(expectedId, id);
        _atraccionRepositorio.Verify(r => r.AgregarAtraccion(It.IsAny<Atraccion>()), Times.Once);
    }

    [TestMethod]
    public void AgregarAtraccion_CuandoAtraccionEsNull_TiraExcepcionArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _atraccionServicio.AgregarAtraccion(null!));
        _atraccionRepositorio.Verify(r => r.AgregarAtraccion(It.IsAny<Atraccion>()), Times.Never);
    }

    [TestMethod]
    public void AgregarAtraccion_CuandoElNombreYaEstaEnUso_TiraArgumentException()
    {
        _atraccionRepositorio
            .Setup(r => r.NombreEnUso(_atraccion.Nombre!))
            .Returns(true);
        Assert.ThrowsException<ArgumentException>(() => _atraccionServicio.AgregarAtraccion(_atraccion));
        _atraccionRepositorio.Verify(r => r.AgregarAtraccion(It.IsAny<Atraccion>()), Times.Never);
        _atraccionRepositorio.Verify(r => r.NombreEnUso(_atraccion.Nombre!), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void EliminarAtraccion_LlamaAlRepositorioCorrectamente()
    {
        var idEliminar = Guid.NewGuid();
        _atraccionRepositorio.Setup(logic => logic.EliminarAtraccion(idEliminar));
        _atraccionServicio.EliminarAtraccion(idEliminar);
        _atraccionRepositorio.Verify(r => r.EliminarAtraccion(idEliminar), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ObtenerAtraccion_LlamaAlRepositorioCorrectamente_RetornaAtraccion()
    {
        var idAtraccion = Guid.NewGuid();
        _atraccionRepositorio.Setup(logic => logic.ObtenerAtraccion(idAtraccion)).Returns(_atraccion);
        _atraccionServicio.ObtenerAtraccion(idAtraccion);
        _atraccionRepositorio.Verify(repo => repo.ObtenerAtraccion(idAtraccion), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ObtenerAtraccion_SiNoExisteAtraccionConEsaID_TiraExcepcion()
    {
        var idAtraccion = Guid.NewGuid();

        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns((Atraccion?)null);

        Assert.ThrowsException<KeyNotFoundException>(() => _atraccionServicio.ObtenerAtraccion(idAtraccion));

        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ObtenerAforoActual_LlamaAlRepositorioCorrectamente_RetornaAforoActualDeAtraccion()
    {
        var idAtraccion = Guid.NewGuid();
        _atraccionRepositorio.Setup(logic => logic.ObtenerAtraccion(idAtraccion)).Returns(_atraccion);
        var resultado = _atraccionServicio.ObtenerAforoActual(idAtraccion);
        Assert.AreEqual(resultado, 5);
    }

    [TestMethod]
    public void ObtenerAtracciones_LlamaAlRepositorioCorrectamente_RetornaAtracciones()
    {
        _atraccionRepositorio.Setup(logic => logic.ObtenerAtracciones()).Returns([_atraccion]);
        List<Atraccion> resultado = _atraccionServicio.ObtenerAtracciones();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual(_atraccion.Nombre, resultado.First().Nombre);
        _atraccionRepositorio.Verify(r => r.ObtenerAtracciones(), Times.Once);
    }

    [TestMethod]
    public void ObtenerAtracciones_CuandoNoHayAtracciones_RetornaListaVacia()
    {
        _atraccionRepositorio.Setup(logic => logic.ObtenerAtracciones()).Returns([]);
        List<Atraccion> resultado = _atraccionServicio.ObtenerAtracciones();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
        _atraccionRepositorio.Verify(r => r.ObtenerAtracciones(), Times.Once);
    }

    [TestMethod]
    public void ObtenerCapacidadRestante_LlamaAlRepositorioCorrectamente_RetornaCapacidadRestanteDeAtraccion()
    {
        var idAtraccion = Guid.NewGuid();
        _atraccionRepositorio.Setup(logic => logic.ObtenerAtraccion(idAtraccion)).Returns(_atraccion);
        var resultado = _atraccionServicio.ObtenerCapacidadRestanteActual(idAtraccion);
        Assert.AreEqual(resultado, 10);
        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
    }

    [TestMethod]
    public void ObtenerCapacidadRestanteActual_CuandoAforoIgualCapacidad_RetornaCero()
    {
        var id = Guid.NewGuid();
        var atraccion = new Atraccion { CapacidadMaxima = 5, AforoActual = 5 };

        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(id)).Returns(atraccion);

        var restante = _atraccionServicio.ObtenerCapacidadRestanteActual(id);

        Assert.AreEqual(0, restante);
    }

    [TestMethod]
    public void ObtenerCapacidadRestanteActual_SiNoExisteAtraccion_TiraExcepcion()
    {
        var idAtraccion = Guid.NewGuid();

        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns((Atraccion?)null);

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _atraccionServicio.ObtenerCapacidadRestanteActual(idAtraccion));

        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ModificarAtraccion_SiNoExisteAtraccion_TiraExcepcion()
    {
        var idAtraccion = Guid.NewGuid();
        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns((Atraccion?)null);
        Assert.ThrowsException<KeyNotFoundException>(() =>
            _atraccionServicio.ModificarAtraccion(idAtraccion, _atraccion));

        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ModificarAtraccion_LlamaCorrectamenteAlRepositorio_ModificaCorrectamenteLosDatos()
    {
        var id = Guid.NewGuid();

        var existente = new Atraccion
        {
            Id = id,
            Nombre = "Viejo nombre",
            Tipo = "Simulador",
            Descripcion = "desc vieja",
            CapacidadMaxima = 10,
            EdadMinima = 5,
            AforoActual = 2
        };

        var nueva = new Atraccion
        {
            Nombre = "Nuevo nombre",
            Tipo = "Montaña rusa",
            Descripcion = "desc nueva",
            CapacidadMaxima = 20,
            EdadMinima = 8,
            AforoActual = 3
        };

        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(id)).Returns(existente);
        _atraccionRepositorio.Setup(r => r.ModificarAtraccion(id, existente));
        _atraccionServicio.ModificarAtraccion(id, nueva);
        Assert.AreEqual(nueva.Tipo, existente.Tipo);
        Assert.AreEqual(nueva.Descripcion, existente.Descripcion);
        Assert.AreEqual(nueva.CapacidadMaxima, existente.CapacidadMaxima);
        Assert.AreEqual(nueva.EdadMinima, existente.EdadMinima);
        Assert.AreEqual(nueva.AforoActual, existente.AforoActual);

        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(id), Times.Once);
        _atraccionRepositorio.Verify(r => r.ModificarAtraccion(id, existente), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ExisteAtraccion_CuandoLaAtraccionExiste_EntoncesDevuelveTrue()
    {
        var atraccionID = Guid.NewGuid();
        _atraccionRepositorio.Setup(r => r.ExisteAtraccion(atraccionID)).Returns(true);

        var resultado = _atraccionServicio.ExisteAtraccion(atraccionID);

        Assert.IsTrue(resultado);

        _atraccionRepositorio.Verify(r => r.ExisteAtraccion(atraccionID), Times.Once);
    }

    [TestMethod]
    public void ExisteAtraccion_CuandoLaAtraccionNoExiste_EntoncesDevuelveFalse()
    {
        var atraccionID = Guid.NewGuid();
        _atraccionRepositorio.Setup(r => r.ExisteAtraccion(atraccionID)).Returns(false);

        var resultado = _atraccionServicio.ExisteAtraccion(atraccionID);

        Assert.IsFalse(resultado);

        _atraccionRepositorio.Verify(r => r.ExisteAtraccion(atraccionID), Times.Once);
    }

    [TestMethod]
    public void ObtenerIncidenciasPorAtraccion_CuandoAtraccionExiste_EntoncesRetornaListaDeIncidencias()
    {
        var idAtraccion = Guid.NewGuid();
        var incidencia = new Incidencia("Test", "Descripción", 60, DateTime.Now, idAtraccion);
        _atraccion.AgregarIncidencia(incidencia);
        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns(_atraccion);
        List<Incidencia> incidencias = _atraccionServicio.ObtenerIncidenciasPorAtraccion(idAtraccion);
        Assert.AreEqual(1, incidencias.Count);
        Assert.AreEqual(incidencia, incidencias[0]);
        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
    }

    [TestMethod]
    public void ObtenerIncidenciasActivas_CuandoHayIncidenciasActivas_EntoncesRetornaListaDeActivas()
    {
        var idAtraccion = Guid.NewGuid();
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 30, 0);
        var incidenciaActiva = new Incidencia("Activa", "Mantenimiento en curso", 60,
            new DateTime(2025, 11, 5, 10, 0, 0), idAtraccion);
        var incidenciaInactiva = new Incidencia("Inactiva", "Mantenimiento pasado", 60,
            new DateTime(2025, 11, 4, 10, 0, 0), idAtraccion);
        _atraccion.Incidencias.Add(incidenciaActiva);
        _atraccion.Incidencias.Add(incidenciaInactiva);
        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns(_atraccion);
        _fechaHoraServicioMock.Setup(f => f.ObtenerAhora()).Returns(fechaHoraActual);
        List<Incidencia> incidenciasActivas = _atraccionServicio.ObtenerIncidenciasActivas(idAtraccion);
        Assert.AreEqual(1, incidenciasActivas.Count);
        Assert.AreEqual(incidenciaActiva, incidenciasActivas[0]);
        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _fechaHoraServicioMock.Verify(f => f.ObtenerAhora(), Times.Once);
    }

    [TestMethod]
    public void ObtenerIncidenciasActivas_CuandoNoHayIncidenciasActivas_EntoncesRetornaListaVacia()
    {
        var idAtraccion = Guid.NewGuid();
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidenciaInactiva = new Incidencia("Inactiva", "Mantenimiento pasado", 60,
            new DateTime(2025, 11, 4, 10, 0, 0), idAtraccion);
        _atraccion.Incidencias.Add(incidenciaInactiva);
        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns(_atraccion);
        _fechaHoraServicioMock.Setup(f => f.ObtenerAhora()).Returns(fechaHoraActual);
        List<Incidencia> incidenciasActivas = _atraccionServicio.ObtenerIncidenciasActivas(idAtraccion);
        Assert.AreEqual(0, incidenciasActivas.Count);
        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _fechaHoraServicioMock.Verify(f => f.ObtenerAhora(), Times.Once);
    }

    [TestMethod]
    public void TieneIncidenciasActivas_CuandoHayIncidenciasActivas_EntoncesRetornaTrue()
    {
        var idAtraccion = Guid.NewGuid();
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 30, 0);
        var incidenciaActiva = new Incidencia("Activa", "Mantenimiento en curso", 60,
            new DateTime(2025, 11, 5, 10, 0, 0), idAtraccion);
        _atraccion.Incidencias.Add(incidenciaActiva);
        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns(_atraccion);
        _fechaHoraServicioMock.Setup(f => f.ObtenerAhora()).Returns(fechaHoraActual);
        var tieneActivas = _atraccionServicio.TieneIncidenciasActivas(idAtraccion);
        Assert.IsTrue(tieneActivas);
        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _fechaHoraServicioMock.Verify(f => f.ObtenerAhora(), Times.Once);
    }

    [TestMethod]
    public void TieneIncidenciasActivas_CuandoNoHayIncidenciasActivas_EntoncesRetornaFalse()
    {
        var idAtraccion = Guid.NewGuid();
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 0, 0);
        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns(_atraccion);
        _fechaHoraServicioMock.Setup(f => f.ObtenerAhora()).Returns(fechaHoraActual);
        var tieneActivas = _atraccionServicio.TieneIncidenciasActivas(idAtraccion);
        Assert.IsFalse(tieneActivas);
        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _fechaHoraServicioMock.Verify(f => f.ObtenerAhora(), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void AgregarAtraccion_CuandoNombreEsStringEmpty_TiraArgumentException()
    {
        var atraccion = new Atraccion
        {
            Nombre = string.Empty,
            Tipo = "Montaña rusa",
            Descripcion = "Test",
            EdadMinima = 10,
            CapacidadMaxima = 100,
            AforoActual = 0
        };
        Assert.ThrowsException<ArgumentException>(() => _atraccionServicio.AgregarAtraccion(atraccion));
        _atraccionRepositorio.Verify(r => r.AgregarAtraccion(It.IsAny<Atraccion>()), Times.Never);
        _atraccionRepositorio.Verify(r => r.NombreEnUso(It.IsAny<string>()), Times.Never);
    }

    [TestMethod]
    public void ObtenerIncidenciasPorAtraccion_CuandoAtraccionNoExiste_TiraKeyNotFoundException()
    {
        var idAtraccion = Guid.NewGuid();
        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns((Atraccion?)null);
        Assert.ThrowsException<KeyNotFoundException>(() =>
            _atraccionServicio.ObtenerIncidenciasPorAtraccion(idAtraccion));
        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ObtenerIncidenciasActivas_CuandoAtraccionNoExiste_TiraKeyNotFoundException()
    {
        var idAtraccion = Guid.NewGuid();
        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns((Atraccion?)null);
        Assert.ThrowsException<KeyNotFoundException>(() =>
            _atraccionServicio.ObtenerIncidenciasActivas(idAtraccion));
        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
        _fechaHoraServicioMock.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void TieneIncidenciasActivas_CuandoAtraccionNoExiste_TiraKeyNotFoundException()
    {
        var idAtraccion = Guid.NewGuid();
        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns((Atraccion?)null);
        Assert.ThrowsException<KeyNotFoundException>(() =>
            _atraccionServicio.TieneIncidenciasActivas(idAtraccion));
        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
        _fechaHoraServicioMock.VerifyNoOtherCalls();
    }
}
