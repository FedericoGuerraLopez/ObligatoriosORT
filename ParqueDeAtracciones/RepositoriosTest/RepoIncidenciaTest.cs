using DataAccess;
using DataAccess.Repositorios;
using Dominio;

namespace RepositoriosTest;

[TestClass]
public class RepoIncidenciaTest
{
    private InMemoryContextoSQLFactory? _contextFactory;
    private ContextoSQL? _contexto;
    private RepoIncidencia? _repoIncidencia;
    private Incidencia? _incidencia;
    private Atraccion? _atraccion;

    [TestInitialize]
    public void OnTestInitialize()
    {
        _contextFactory = new InMemoryContextoSQLFactory();
        _contexto = _contextFactory.CreateContextoDB();
        _repoIncidencia = new RepoIncidencia(_contexto);
        _atraccion = new Atraccion();
        _contexto.Atracciones.Add(_atraccion);
        _contexto.SaveChanges();
        _incidencia = new Incidencia("Mantenimiento preventivo", "Revisión mensual de sistemas", 120,
            new DateTime(2025, 11, 10, 8, 0, 0), _atraccion.Id);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void ObtenerTodasLasIncidencias_CuandoLLamoAObtenerIncidencias_EntoncesDevuelveTodasLasIncidencias()
    {
        _repoIncidencia?.CrearIncidencia(_incidencia!);
        List<Incidencia> incidencias = _repoIncidencia!.ObtenerIncidencias();
        Assert.AreEqual(incidencias.Count, 1);
    }

    [TestMethod]
    public void ObtenerIncidencias_CuandoNoHayIncidencias_EntoncesDevuelveListaEsVacia()
    {
        List<Incidencia> incidencias = _repoIncidencia!.ObtenerIncidencias();
        Assert.IsNotNull(incidencias);
        Assert.AreEqual(incidencias.Count, 0);
    }

    [TestMethod]
    public void CrearIncidencia_CuandoLaIncidenciaEsValida_EntoncesSeAgregaCorrectamenteALaDB()
    {
        _repoIncidencia?.CrearIncidencia(_incidencia!);
        List<Incidencia> incidencias = _repoIncidencia!.ObtenerIncidencias();
        Assert.AreEqual(incidencias.Count, 1);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ObtenerIncidencia_CuandoNoExisteIncidenciaConEseId_LanzaExcepcion()
    {
        var idFalsa = Guid.NewGuid();
        _repoIncidencia?.ObtenerIncidencia(idFalsa);
    }

    [TestMethod]
    public void ObtenerIncidencia_CuandoExisteIncidenciaConEseID_RetornaLaIncidenciaConSusDatosCorrectos()
    {
        _repoIncidencia?.CrearIncidencia(_incidencia!);
        Incidencia? incidencia = _repoIncidencia?.ObtenerIncidencia(_incidencia!.Id);
        Assert.IsNotNull(incidencia);
        Assert.AreEqual(incidencia.Id, _incidencia!.Id);
    }

    [TestMethod]
    public void ExisteIncidencia_CuandoIncidenciaExiste_EntoncesRetornaTrue()
    {
        _repoIncidencia?.CrearIncidencia(_incidencia!);
        var resultado = _repoIncidencia?.ExisteIncidencia(_incidencia!.Id);
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void ExisteIncidencia_CuandoIncidenciaNoExiste_EntoncesRetornaFalse()
    {
        var resultado = _repoIncidencia?.ExisteIncidencia(_incidencia!.Id);
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    [ExpectedException(typeof(Microsoft.EntityFrameworkCore.DbUpdateException))]
    public void CrearIncidencia_CuandoYaExisteMismoId_EntoncesLanzaDbUpdateException()
    {
        _repoIncidencia!.CrearIncidencia(_incidencia!);
        _repoIncidencia!.CrearIncidencia(_incidencia!);
    }

    [TestMethod]
    public void EliminarIncidencia_CuandoIncidenciaExiste_EntoncesSeEliminaCorrectamente()
    {
        _repoIncidencia?.CrearIncidencia(_incidencia!);
        _repoIncidencia?.EliminarIncidencia(_incidencia!.Id);
        List<Incidencia> incidencias = _repoIncidencia!.ObtenerIncidencias();
        Assert.AreEqual(incidencias.Count, 0);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void EliminarIncidencia_CuandoIncidenciaNoExiste_LanzaExcepcion()
    {
        var idFalsa = Guid.NewGuid();
        _repoIncidencia?.EliminarIncidencia(idFalsa);
    }

    [TestMethod]
    public void CrearIncidencia_CuandoSeCreaBien_EntoncesRetornaElId()
    {
        Guid idRetornado = _repoIncidencia!.CrearIncidencia(_incidencia!);
        Assert.AreEqual(_incidencia!.Id, idRetornado);
    }
}
