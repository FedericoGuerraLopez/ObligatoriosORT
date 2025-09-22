using DataAccess.Repositorios.Interfaces;
using Dominio;
using Modelos.Request;
using Modelos.Response;
using Moq;
using Servicios;

namespace ServiciosTest;

[TestClass]
public class AtraccionServicioTest
{
    private static Mock<IRepoAtraccion> _atraccionRepositorio = null;
    private AtraccionServicio _atraccionServicio = null;
    private Atraccion _atraccion = null;
    private AtraccionResponse _atraccionResponse = null;
    private AtraccionRequest _atraccionRequest = null;

    [TestInitialize]
    public void OnInitialized()
    {
        _atraccionRepositorio = new Mock<IRepoAtraccion>(MockBehavior.Strict);
        _atraccionServicio = new AtraccionServicio(_atraccionRepositorio.Object);
        _atraccion = new Atraccion();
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
        _atraccionRequest = new AtraccionRequest()
        {
            Nombre = "Subi baja supremo",
            Tipo = "subi baja",
            Descripcion = "supermo",
            CapacidadMaxima = 2,
            EdadMinima = 100,
            AforoActual = 0
        };
    }

    [TestMethod]
    public void AgregarAtraccion_LlamaAlRepositorioCorrectamente_EntoncesRetornaAtraccionCorrespondiente()
    {
        var expectedId = Guid.NewGuid();
        _atraccionRepositorio.Setup(r => r.NombreEnUso(_atraccion.Nombre)).Returns(false);
        _atraccionRepositorio.Setup(r => r.AgregarAtraccion(_atraccion)).Returns(expectedId);
        var id = _atraccionServicio.AgregarAtraccion(_atraccion);
        Assert.AreEqual(expectedId, id);
        _atraccionRepositorio.Verify(r => r.AgregarAtraccion(It.IsAny<Atraccion>()), Times.Once);
    }

    [TestMethod]
    public void AgregarAtraccion_CuandoAtraccionEsNull_TiraExcepcionArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => _atraccionServicio.AgregarAtraccion(null));
        _atraccionRepositorio.Verify(r => r.AgregarAtraccion(It.IsAny<Atraccion>()), Times.Never);
    }

    [TestMethod]
    public void AgregarAtraccion_CuandoElNombreYaEstaEnUso_TiraArgumentException()
    {
        _atraccionRepositorio
            .Setup(r => r.NombreEnUso(_atraccion.Nombre))
            .Returns(true);
        var ex = Assert.ThrowsException<ArgumentException>(
            () => _atraccionServicio.AgregarAtraccion(_atraccion)
        );
        _atraccionRepositorio.Verify(r => r.AgregarAtraccion(It.IsAny<Atraccion>()), Times.Never);
        _atraccionRepositorio.Verify(r => r.NombreEnUso(_atraccion.Nombre), Times.Once);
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

        Assert.ThrowsException<KeyNotFoundException>(
            () => _atraccionServicio.ObtenerAtraccion(idAtraccion));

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
        var idAtraccion = Guid.NewGuid();
        _atraccionRepositorio.Setup(logic => logic.ObtenerAtracciones()).Returns(new List<Atraccion>(){ _atraccion });
        var resultado = _atraccionServicio.ObtenerAtracciones();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual(_atraccion.Nombre, resultado.First().Nombre);
        _atraccionRepositorio.Verify(r => r.ObtenerAtracciones(), Times.Once);
    }

    [TestMethod]
    public void ObtenerAtracciones_CuandoNoHayAtracciones_RetornaListaVacia()
    {
        var idAtraccion = Guid.NewGuid();
        _atraccionRepositorio.Setup(logic => logic.ObtenerAtracciones()).Returns(new List<Atraccion>());
        var resultado = _atraccionServicio.ObtenerAtracciones();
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

        Assert.ThrowsException<KeyNotFoundException>(
            () => _atraccionServicio.ObtenerCapacidadRestanteActual(idAtraccion));

        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ObtenerCantidadDeIncidencias_LlamaAlRepositorioCorrectamente_RetornaCantidadDeIncidenciasDeAtraccion()
    {
        var idAtraccion = Guid.NewGuid();
        _atraccionRepositorio.Setup(logic => logic.ObtenerAtraccion(idAtraccion)).Returns(_atraccion);
        var resultado = _atraccionServicio.ObtenerCantidadDeIncidencias(idAtraccion);
        Assert.AreEqual(resultado, 0);
        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
    }

    [TestMethod]
    public void ObtenerCapacidadDeIncidencias_SiNoExisteAtraccion_TiraExcepcion()
    {
        var idAtraccion = Guid.NewGuid();

        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns((Atraccion?)null);

        Assert.ThrowsException<KeyNotFoundException>(
            () => _atraccionServicio.ObtenerCantidadDeIncidencias(idAtraccion));

        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void AgregarIncidenciaPorID_LlamaAlRepositorioCorerctamente_AumentaCorrectamenteLaIncidenciaDeAtraccion()
    {
        var idAtraccion = Guid.NewGuid();
        _atraccionRepositorio.Setup(logic => logic.ObtenerAtraccion(idAtraccion)).Returns(_atraccion);
        _atraccionServicio.AgregarIncidenciaPorID(idAtraccion);
        Assert.AreEqual(_atraccion.CantidadIncidencias, 1);
        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
    }

    [TestMethod]
    public void AgregarIncidenciaPorID_SiNoExisteAtraccion_TiraExcepcion()
    {
        var idAtraccion = Guid.NewGuid();

        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns((Atraccion?)null);

        Assert.ThrowsException<KeyNotFoundException>(
            () => _atraccionServicio.AgregarIncidenciaPorID(idAtraccion));

        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void EliminarIncidenciaPorID_LlamaAlRepositorioCorerctamente_DecrementaCorrectamenteLaIncidenciaDeAtraccion()
    {
        var idAtraccion = Guid.NewGuid();
        _atraccion.CantidadIncidencias = 3;
        _atraccionRepositorio.Setup(logic => logic.ObtenerAtraccion(idAtraccion)).Returns(_atraccion);
        _atraccionServicio.EliminarIncidenciaPorID(idAtraccion);
        Assert.AreEqual(_atraccion.CantidadIncidencias, 2);
        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
    }

    [TestMethod]
    public void EliminarIncidenciaPorID_SiNoExisteAtraccion_TiraExcepcion()
    {
        var idAtraccion = Guid.NewGuid();

        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns((Atraccion?)null);

        Assert.ThrowsException<KeyNotFoundException>(
            () => _atraccionServicio.EliminarIncidenciaPorID(idAtraccion));

        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ModificarAforoActual_SiNoExisteAtraccion_TiraExcepcion()
    {
        var idAtraccion = Guid.NewGuid();
        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns((Atraccion?)null);
        Assert.ThrowsException<KeyNotFoundException>(
            () => _atraccionServicio.ModificarAforoActual(idAtraccion,_atraccion));

        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ModificarAforoActual_LlamaAlRepositorioCorrectamente_ModificaCorrectamenteElAforo()
    {
        var idAtraccion = Guid.NewGuid();
        Atraccion atraccionNuevoAforo = new Atraccion() { AforoActual = 10 };
        var aforoAntesDeModificar = _atraccion.AforoActual;
        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns(_atraccion);

        _atraccionServicio.ModificarAforoActual(idAtraccion, atraccionNuevoAforo);
        Assert.AreEqual(10, _atraccion.AforoActual);
        Assert.AreNotEqual(_atraccion.AforoActual, aforoAntesDeModificar);
        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(idAtraccion), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ModificarAtraccion_SiNoExisteAtraccion_TiraExcepcion()
    {
        var idAtraccion = Guid.NewGuid();
        _atraccionRepositorio.Setup(r => r.ObtenerAtraccion(idAtraccion)).Returns((Atraccion?)null);
        Assert.ThrowsException<KeyNotFoundException>(
            () => _atraccionServicio.ModificarAtraccion(idAtraccion,_atraccion));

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
        _atraccionServicio.ModificarAtraccion(id, nueva);
        Assert.AreEqual(nueva.Nombre, existente.Nombre);
        Assert.AreEqual(nueva.Tipo, existente.Tipo);
        Assert.AreEqual(nueva.Descripcion, existente.Descripcion);
        Assert.AreEqual(nueva.CapacidadMaxima, existente.CapacidadMaxima);
        Assert.AreEqual(nueva.EdadMinima, existente.EdadMinima);
        Assert.AreEqual(nueva.AforoActual, existente.AforoActual);

        _atraccionRepositorio.Verify(r => r.ObtenerAtraccion(id), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }
}
