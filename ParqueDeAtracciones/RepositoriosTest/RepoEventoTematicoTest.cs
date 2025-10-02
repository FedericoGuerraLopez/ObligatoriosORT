using DataAccess;
using DataAccess.Repositorios;
using Dominio;

namespace RepositoriosTest;

[TestClass]
public class RepoEventoTematicoTest
{
    private InMemoryContextoSQLFactory? _contextFactory;
    private ContextoSQL? _contexto;
    private RepoEventoTematico? _repo;

    // Datos base
    private string _nombre1 = "Noche de Dinosaurios";
    private string _nombre2 = "CyberPunk Fest";
    private DateTime _fecha1 = new DateTime(2025, 10, 10, 20, 0, 0);
    private DateTime _fecha2 = new DateTime(2025, 12, 31, 22, 30, 0);
    private int _aforo1 = 100;
    private int _aforo2 = 250;
    private int _costo1 = 500;
    private int _costo2 = 1200;

    private EventoTematico _ev1 = null!;
    private EventoTematico _ev2 = null!;

    [TestInitialize]
    public void Setup()
    {
        _contextFactory = new InMemoryContextoSQLFactory();
        _contexto = _contextFactory.CreateContextoDB();
        _repo = new RepoEventoTematico(_contexto);

        _ev1 = new EventoTematico(_nombre1, _fecha1, _aforo1, _costo1);
        _ev2 = new EventoTematico(_nombre2, _fecha2, _aforo2, _costo2);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AgregarEventoTematico_CuandoEsValido_AgregaYDevuelveId()
    {
        Guid id = _repo!.AgregarEventoTematico(_ev1);

        Assert.AreNotEqual(Guid.Empty, id);

        List<EventoTematico> todos = _repo.ObtenerTodosLosEventosTematicos();
        Assert.AreEqual(1, todos.Count);
        Assert.AreEqual(_ev1.Nombre, todos.First().Nombre);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AgregarEventoTematico_CuandoYaExisteMismoId_LanzaExcepcion()
    {
        _repo!.AgregarEventoTematico(_ev1);
        _repo!.AgregarEventoTematico(_ev1);
    }

    [TestMethod]
    public void ObtenerTodos_CuandoNoHayEventos_RetornaListaVacia()
    {
        List<EventoTematico> respuesta = _repo!.ObtenerTodosLosEventosTematicos();

        Assert.IsNotNull(respuesta);
        Assert.AreEqual(0, respuesta.Count);
    }

    [TestMethod]
    public void ObtenerTodos_CuandoHayEventos_RetornaListaConEventos()
    {
        _repo!.AgregarEventoTematico(_ev1);
        _repo!.AgregarEventoTematico(_ev2);

        List<EventoTematico> respuesta = _repo!.ObtenerTodosLosEventosTematicos();

        Assert.AreEqual(2, respuesta.Count);
        Assert.IsTrue(respuesta.Any(e => e.Nombre == _nombre1));
        Assert.IsTrue(respuesta.Any(e => e.Nombre == _nombre2));
    }

    [TestMethod]
    public void ObtenerEvento_CuandoExisteId_RetornaConDatosCorrectos()
    {
        // Arrange
        var nombre = "Noche de Dinosaurios";
        var fecha = new DateTime(2025, 10, 10, 20, 0, 0);
        var aforo = 100;
        var costo = 500;
        var ev = new EventoTematico(nombre, fecha, aforo, costo);

        _repo!.AgregarEventoTematico(ev);

        // Act
        EventoTematico? resultado = _repo.ObtenerEventoTematico(ev.Id);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(ev.Id, resultado.Id);
        Assert.AreEqual(ev.Nombre, resultado.Nombre);
        Assert.AreEqual(ev.FechaHora, resultado.FechaHora);
        Assert.AreEqual(ev.Aforo, resultado.Aforo);
        Assert.AreEqual(ev.CostoAdicional, resultado.CostoAdicional);
        Assert.AreEqual(ev.Atracciones.Count, resultado.Atracciones.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ObtenerEvento_CuandoNoExisteId_LanzaExcepcion()
    {
        _repo!.ObtenerEventoTematico(Guid.NewGuid());
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void Eliminar_CuandoNoExisteId_LanzaExcepcion()
    {
        _repo!.EliminarEventoTematico(Guid.NewGuid());
    }

    [TestMethod]
    public void Eliminar_CuandoExisteId_EliminaCorrectamente()
    {
        _repo!.AgregarEventoTematico(_ev1);

        // Act
        _repo!.EliminarEventoTematico(_ev1.Id);

        // Assert
        List<EventoTematico> eventos = _repo!.ObtenerTodosLosEventosTematicos();
        Assert.IsNotNull(eventos);
        Assert.AreEqual(0, eventos.Count);
    }

    [TestMethod]
    public void NombreEnUso_CuandoNoEstaEnUso_RetornaFalse()
    {
        var enUso = _repo!.NombreEnUso("NombreInexistente");

        Assert.IsFalse(enUso);
    }

    [TestMethod]
    public void NombreEnUso_CuandoEstaEnUso_RetornaTrue()
    {
        _repo!.AgregarEventoTematico(_ev1);

        var enUso = _repo!.NombreEnUso(_nombre1);

        Assert.IsTrue(enUso);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AgregarEventoTematico_CuandoYaExisteMismoNombre_LanzaExcepcion()
    {
        _repo!.AgregarEventoTematico(_ev1);

        var otroConMismoNombre = new EventoTematico(_nombre1, _fecha2, _aforo2, _costo2);
        _repo!.AgregarEventoTematico(otroConMismoNombre);
    }
}
