using DataAccess;
using DataAccess.Repositorios;
using Dominio;

namespace RepositoriosTest;

[TestClass]
public class RepoAtraccionTest
{
    private int _aforoActual;
    private Atraccion? _atraccion;
    private Atraccion? _atraccion2;
    private int _cantidadIncidencias;
    private int _capacidadMaxima;
    private InMemoryContextoSQLFactory? _contextFactory;
    private ContextoSQL? _contexto;
    private string? _descripcion;
    private int _edadMinima;
    private string? _nombreAtraccion;
    private RepoAtraccion? _repoAtraccion;
    private string? _tipoAtraccion;

    [TestInitialize]
    public void Inicializar()
    {
        _contextFactory = new InMemoryContextoSQLFactory();
        _contexto = _contextFactory.CreateContextoDB();
        _repoAtraccion = new RepoAtraccion(_contexto);

        _nombreAtraccion = "Salton en el End";
        _tipoAtraccion = "Simulador";
        _edadMinima = 18;
        _capacidadMaxima = 15;
        _aforoActual = 5;
        _descripcion = "Parkour de minecraft";
        _cantidadIncidencias = 0;

        _atraccion = new Atraccion(_nombreAtraccion, _tipoAtraccion, _edadMinima, _aforoActual, _capacidadMaxima,
            _descripcion, _cantidadIncidencias);
        _atraccion2 = new Atraccion(_nombreAtraccion, _tipoAtraccion, _edadMinima, _aforoActual, _capacidadMaxima,
            _descripcion, _cantidadIncidencias);
    }

    [TestCleanup]
    public void Limpieza()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AgregarAtraccion_CuandoAtraccionEsValida_EntoncesAgregaAtraccion()
    {
        _repoAtraccion?.AgregarAtraccion(_atraccion!);
        List<Atraccion>? atracciones = _repoAtraccion?.ObtenerAtracciones();
        Assert.IsNotNull(atracciones);
        Assert.AreEqual(atracciones.Count, 1);
        Assert.AreEqual(atracciones.First().Id, _atraccion!.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AgregarAtraccion_CuandoYaExisteAtraccionConEseID_EntoncesTiraExcepcion()
    {
        _repoAtraccion?.AgregarAtraccion(_atraccion!);
        _repoAtraccion?.AgregarAtraccion(_atraccion!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AgregarAtraccion_CuandoYaExisteAtraccionConEseNombre_EntoncesTiraExcepcion()
    {
        _repoAtraccion?.AgregarAtraccion(_atraccion!);
        _repoAtraccion?.AgregarAtraccion(_atraccion!);
    }

    [TestMethod]
    public void ObtenerAtracciones_CuandoNoHayAtracciones_EntoncesDevuelveListaEsVacia()
    {
        List<Atraccion>? respuesta = _repoAtraccion?.ObtenerAtracciones();
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(respuesta.Count, 0);
    }

    [TestMethod]
    public void ObtenerAtracciones_CuandoHayAtracciones_RetornaListaConAtracciones()
    {
        _repoAtraccion?.AgregarAtraccion(_atraccion!);
        _repoAtraccion?.AgregarAtraccion(_atraccion2!);
        List<Atraccion>? respuesta = _repoAtraccion?.ObtenerAtracciones();
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(respuesta.Count, 2);
        Assert.IsTrue(respuesta.Any(a => a.Id == _atraccion?.Id));
        Assert.IsTrue(respuesta.Any(a => a.Id == _atraccion?.Id));
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ObtenerAtraccion_CuandoNoExisteAtraccionConEseID_TiraExcepcion()
    {
        var idFalsa = Guid.NewGuid();
        _repoAtraccion?.ObtenerAtraccion(idFalsa);
    }

    [TestMethod]
    public void ObtenerAtraccion_CuandoExisteAtraccionConEseID_RetornaLaAtraccionConSusDatosCorrectos()
    {
        _repoAtraccion?.AgregarAtraccion(_atraccion!);
        Atraccion? resultado = _repoAtraccion?.ObtenerAtraccion(_atraccion!.Id);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(resultado.Id, _atraccion!.Id);
        Assert.AreEqual(resultado.Nombre, _atraccion!.Nombre);
        Assert.AreEqual(resultado.CantidadIncidencias, _atraccion!.CantidadIncidencias);
        Assert.AreEqual(resultado.AforoActual, _atraccion!.AforoActual);
        Assert.AreEqual(resultado.Descripcion, _atraccion!.Descripcion);
        Assert.AreEqual(resultado.Tipo, _atraccion!.Tipo);
        Assert.AreEqual(resultado.EdadMinima, _atraccion!.EdadMinima);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void EliminarAtraccion_CuandoNoExisteAtraccionConEseID_TiraExcepcion()
    {
        var idFalsa = Guid.NewGuid();
        _repoAtraccion?.EliminarAtraccion(idFalsa);
    }

    [TestMethod]
    public void EliminarAtraccion_CuandoIdEsValido_EliminaAtraccion()
    {
        _repoAtraccion!.AgregarAtraccion(_atraccion!);

        _repoAtraccion!.EliminarAtraccion(_atraccion!.Id);

        List<Atraccion> atracciones = _repoAtraccion.ObtenerAtracciones();
        Assert.IsNotNull(atracciones);
        Assert.AreEqual(atracciones.Count, 0);
    }

    [TestMethod]
    public void NombreEnUso_CuandoNombreNoEstaEnUso_RetornaFalse()
    {
        var result = _repoAtraccion!.NombreEnUso("Goku");
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void NombreEnUso_CuandoNombreEstaEnUso_RetornaTrue()
    {
        _repoAtraccion!.AgregarAtraccion(_atraccion!);
        var result = _repoAtraccion!.NombreEnUso(_nombreAtraccion!);
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void ModificarAtraccion_CuandoExiste_ModificaCorrectamente()
    {
        var atraccion = new Atraccion
        {
            Nombre = "Montaña Original",
            Tipo = "Montaña rusa",
            Descripcion = "Descripción original",
            EdadMinima = 10,
            CapacidadMaxima = 20,
            AforoActual = 5,
            CantidadIncidencias = 0
        };

        var id = _repoAtraccion!.AgregarAtraccion(atraccion);

        var modificada = new Atraccion
        {
            Nombre = "Montaña Modificada",
            Tipo = "Simulador",
            Descripcion = "Nueva descripción",
            EdadMinima = 12,
            CapacidadMaxima = 30,
            AforoActual = 10,
            CantidadIncidencias = 2
        };

        _repoAtraccion.ModificarAtraccion(id, modificada);
        var resultado = _repoAtraccion.ObtenerAtraccion(id);
        Assert.AreEqual("Montaña Modificada", resultado.Nombre);
        Assert.AreEqual("Simulador", resultado.Tipo);
        Assert.AreEqual("Nueva descripción", resultado.Descripcion);
        Assert.AreEqual(12, resultado.EdadMinima);
        Assert.AreEqual(30, resultado.CapacidadMaxima);
        Assert.AreEqual(10, resultado.AforoActual);
        Assert.AreEqual(2, resultado.CantidadIncidencias);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ModificarAtraccion_CuandoNoExiste_LanzaExcepcion()
    {
        var idInexistente = Guid.NewGuid();
        var atraccion = new Atraccion();
        _repoAtraccion!.ModificarAtraccion(idInexistente, atraccion);
    }

    [TestMethod]
    public void ExisteAtraccion_CuandoExiste_RetornaTrue()
    {
        _repoAtraccion!.AgregarAtraccion(_atraccion!);
        var resultado = _repoAtraccion.ExisteAtraccion(_atraccion!.Id);
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void ExisteAtraccion_CuandoNoExiste_RetornaFalse()
    {
        var idInexistente = Guid.NewGuid();
        var resultado = _repoAtraccion!.ExisteAtraccion(idInexistente);
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void GuardarCambios_CuandoHayCambiosTrackeados_EntoncesPersiste()
    {
        _repoAtraccion!.AgregarAtraccion(_atraccion!);
        var id = _atraccion!.Id;
        var tracked = _contexto!.Set<Atraccion>().First(a => a.Id == id);
        tracked.Nombre = "Nombre Editado Sin Repo";
        tracked.AforoActual = _aforoActual + 3;
        _repoAtraccion.GuardarCambios();
        var reloaded = _repoAtraccion.ObtenerAtraccion(id);
        Assert.AreEqual("Nombre Editado Sin Repo", reloaded.Nombre);
        Assert.AreEqual(_aforoActual + 3, reloaded.AforoActual);
    }
}
