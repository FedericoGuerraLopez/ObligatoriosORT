using DataAccess;
using DataAccess.Repositorios;
using Dominio;

namespace RepositoriosTest;

[TestClass]
public class RepoEventoTematicoTest
{
    private int _aforo1;
    private int _aforo2;
    private InMemoryContextoSQLFactory? _contextFactory;
    private ContextoSQL? _contexto;
    private int _costo1;
    private int _costo2;

    private EventoTematico? _evento1;
    private EventoTematico? _evento2;
    private DateTime _fechaEvento1;
    private DateTime _fechaEvento2;

    // ===== Campos de datos (definidos afuera, valores en TestInitialize) =====
    private string? _nombreEvento1;
    private string? _nombreEvento2;
    private RepoEventoTematico? _repoEvento;

    [TestInitialize]
    public void Inicializar()
    {
        _contextFactory = new InMemoryContextoSQLFactory();
        _contexto = _contextFactory.CreateContextoDB();
        _repoEvento = new RepoEventoTematico(_contexto);

        _nombreEvento1 = "Noche de Dinosaurios";
        _nombreEvento2 = "CyberPunk Fest";
        _fechaEvento1 = new DateTime(2025, 10, 10, 20, 0, 0);
        _fechaEvento2 = new DateTime(2025, 12, 31, 22, 30, 0);
        _aforo1 = 100;
        _aforo2 = 250;
        _costo1 = 500;
        _costo2 = 1200;

        _evento1 = new EventoTematico(_nombreEvento1, _fechaEvento1, _aforo1, _costo1);
        _evento2 = new EventoTematico(_nombreEvento2, _fechaEvento2, _aforo2, _costo2);
    }

    [TestCleanup]
    public void Limpieza()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AgregarEventoTematico_CuandoEventoEsValido_EntoncesAgregaEvento()
    {
        _repoEvento!.AgregarEventoTematico(_evento1!);
        List<EventoTematico> eventos = _repoEvento.ObtenerTodosLosEventosTematicos();

        Assert.IsNotNull(eventos);
        Assert.AreEqual(1, eventos.Count);
        Assert.AreEqual(_evento1!.Id, eventos.First().Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AgregarEventoTematico_CuandoYaExisteEventoConEseID_EntoncesTiraExcepcion()
    {
        _repoEvento!.AgregarEventoTematico(_evento1!);
        _repoEvento!.AgregarEventoTematico(_evento1!); // mismo Id
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AgregarEventoTematico_CuandoYaExisteEventoConEseNombre_EntoncesTiraExcepcion()
    {
        _repoEvento!.AgregarEventoTematico(_evento1!);

        // Distinto Id pero mismo nombre
        var otroMismoNombre = new EventoTematico(_nombreEvento1!, _fechaEvento2, _aforo2, _costo2);
        _repoEvento!.AgregarEventoTematico(otroMismoNombre);
    }

    [TestMethod]
    public void ObtenerEventosTematicos_CuandoNoHayEventos_EntoncesDevuelveListaVacia()
    {
        List<EventoTematico> respuesta = _repoEvento!.ObtenerTodosLosEventosTematicos();

        Assert.IsNotNull(respuesta);
        Assert.AreEqual(0, respuesta.Count);
    }

    [TestMethod]
    public void ObtenerEventosTematicos_CuandoHayEventos_RetornaListaConEventos()
    {
        _repoEvento!.AgregarEventoTematico(_evento1!);
        _repoEvento!.AgregarEventoTematico(_evento2!);

        List<EventoTematico> respuesta = _repoEvento!.ObtenerTodosLosEventosTematicos();

        Assert.IsNotNull(respuesta);
        Assert.AreEqual(2, respuesta.Count);
        Assert.IsTrue(respuesta.Any(e => e.Id == _evento1!.Id));
        Assert.IsTrue(respuesta.Any(e => e.Id == _evento2!.Id));
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ObtenerEventoTematico_CuandoNoExisteEventoConEseID_TiraExcepcion()
    {
        var idFalsa = Guid.NewGuid();
        _repoEvento!.ObtenerEventoTematico(idFalsa);
    }

    [TestMethod]
    public void ObtenerEventoTematico_CuandoExisteEventoConEseID_RetornaElEventoConSusDatosCorrectos()
    {
        _repoEvento!.AgregarEventoTematico(_evento1!);
        EventoTematico? resultado = _repoEvento!.ObtenerEventoTematico(_evento1!.Id);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(_evento1!.Id, resultado.Id);
        Assert.AreEqual(_evento1!.Nombre, resultado.Nombre);
        Assert.AreEqual(_evento1!.FechaHora, resultado.FechaHora);
        Assert.AreEqual(_evento1!.Aforo, resultado.Aforo);
        Assert.AreEqual(_evento1!.CostoAdicional, resultado.CostoAdicional);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void EliminarEventoTematico_CuandoNoExisteEventoConEseID_TiraExcepcion()
    {
        var idFalsa = Guid.NewGuid();
        _repoEvento!.EliminarEventoTematico(idFalsa);
    }

    [TestMethod]
    public void EliminarEventoTematico_CuandoIdEsValido_EliminaEvento()
    {
        _repoEvento!.AgregarEventoTematico(_evento1!);

        _repoEvento!.EliminarEventoTematico(_evento1!.Id);

        List<EventoTematico> eventos = _repoEvento!.ObtenerTodosLosEventosTematicos();
        Assert.IsNotNull(eventos);
        Assert.AreEqual(0, eventos.Count);
    }

    [TestMethod]
    public void NombreEnUso_CuandoNombreNoEstaEnUso_RetornaFalse()
    {
        var result = _repoEvento!.NombreEnUso("NombreQueNoExiste");
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void NombreEnUso_CuandoNombreEstaEnUso_RetornaTrue()
    {
        _repoEvento!.AgregarEventoTematico(_evento1!);
        var result = _repoEvento!.NombreEnUso(_nombreEvento1!);
        Assert.IsTrue(result);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void DecrementarAforoEvento_CuandoNoExiste_LanzaExcepcion()
    {
        _repoEvento!.DecrementarAforoEvento(Guid.NewGuid());
    }

    [TestMethod]
    public void NombreEnUso_CuandoNombreEsNull_RetornaFalse()
    {
        var result = _repoEvento!.NombreEnUso(null);
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void NombreEnUso_CuandoNombreEsBlanco_RetornaFalse()
    {
        var result = _repoEvento!.NombreEnUso("   ");
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void ObtenerEventoTematico_CuandoExiste_IncluyeAtracciones()
    {
        var repo = _repoEvento!;
        var ev = new EventoTematico("Con Atracciones", DateTime.UtcNow, 50, 1000)
        {
            Atracciones = new List<Atraccion>
            {
                new Atraccion("A1", "Simulador", 5, 0, 10, "Desc", 0),
                new Atraccion("A2", "Simulador", 8, 0, 12, "Desc", 0)
            }
        };
        repo.AgregarEventoTematico(ev);

        var obtenido = repo.ObtenerEventoTematico(ev.Id);

        Assert.IsNotNull(obtenido);
        Assert.IsNotNull(obtenido.Atracciones);
        Assert.AreEqual(2, obtenido.Atracciones.Count);
    }

    [TestMethod]
    public void DecrementarAforoEvento_CuandoExiste_DecrementaAforo()
    {
        var ev = new EventoTematico("Evento Aforo", DateTime.UtcNow, 5, 10);
        _repoEvento!.AgregarEventoTematico(ev);

        _repoEvento.DecrementarAforoEvento(ev.Id);

        var recargado = _repoEvento.ObtenerEventoTematico(ev.Id);
        Assert.AreEqual(4, recargado.Aforo);
    }
}
