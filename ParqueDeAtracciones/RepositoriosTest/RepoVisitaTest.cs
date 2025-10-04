using DataAccess;
using DataAccess.Repositorios;
using Dominio;

namespace RepositoriosTest;

[TestClass]
public class RepoVisitaTest
{
    private Guid _atraccion1;
    private Guid _atraccion2;
    private InMemoryContextoSQLFactory? _contextFactory;
    private ContextoSQL? _contexto;
    private DateTime _fecha1;
    private DateTime _fecha2;
    private RepoVisita? _repoVisita;

    // ===== Campos de datos =====
    private Guid _usuario1;
    private Guid _usuario2;

    private Visita? _visita1;
    private Visita? _visita2;

    [TestInitialize]
    public void Inicializar()
    {
        _contextFactory = new InMemoryContextoSQLFactory();
        _contexto = _contextFactory.CreateContextoDB();
        _repoVisita = new RepoVisita(_contexto);

        _usuario1 = Guid.NewGuid();
        _usuario2 = Guid.NewGuid();
        _atraccion1 = Guid.NewGuid();
        _atraccion2 = Guid.NewGuid();
        _fecha1 = new DateTime(2025, 10, 10, 12, 0, 0, DateTimeKind.Utc);
        _fecha2 = new DateTime(2025, 12, 31, 18, 30, 0, DateTimeKind.Utc);

        _visita1 = new Visita(_usuario1, _atraccion1, _fecha1);
        _visita2 = new Visita(_usuario2, _atraccion2, _fecha2);
    }

    [TestCleanup]
    public void Limpieza()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AgregarVisita_CuandoVisitaEsValida_EntoncesAgregaVisita()
    {
        Guid id = _repoVisita!.Crear(_visita1!);

        Visita obtenida = _repoVisita.ObtenerPorId(id);

        Assert.IsNotNull(obtenida);
        Assert.AreEqual(_visita1!.Id, obtenida!.Id);
        Assert.AreEqual(_visita1!.UsuarioId, obtenida.UsuarioId);
        Assert.AreEqual(_visita1!.AtraccionId, obtenida.AtraccionId);
        Assert.AreEqual(_visita1!.FechaVisita, obtenida.FechaVisita);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AgregarVisita_CuandoYaExisteVisitaConEseID_EntoncesTiraExcepcion()
    {
        _repoVisita!.Crear(_visita1!);
        _repoVisita!.Crear(_visita1!);
    }

    [TestMethod]
    public void ObtenerPorId_CuandoNoExiste_EntoncesRetornaNull()
    {
        var idFalso = Guid.NewGuid();

        Visita resultado = _repoVisita!.ObtenerPorId(idFalso);

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void ObtenerPorUsuario_CuandoNoHayVisitas_EntoncesDevuelveListaVacia()
    {
        List<Visita> respuesta = _repoVisita!.ObtenerPorUsuario(_usuario1);

        Assert.IsNotNull(respuesta);
        Assert.AreEqual(0, respuesta.Count);
    }

    [TestMethod]
    public void ObtenerPorUsuario_CuandoHayVisitasDeEseUsuario_RetornaSoloLasDeEseUsuario()
    {
        var v1 = new Visita(_usuario1, _atraccion1, _fecha1);
        var v2 = new Visita(_usuario1, _atraccion2, _fecha2);
        var v3 = new Visita(_usuario2, _atraccion1, _fecha2);

        _repoVisita!.Crear(v1);
        _repoVisita!.Crear(v2);
        _repoVisita!.Crear(v3);

        List<Visita> lista = _repoVisita.ObtenerPorUsuario(_usuario1);

        Assert.IsNotNull(lista);
        Assert.AreEqual(2, lista.Count);
        Assert.IsTrue(lista.Any(v => v.Id == v1.Id));
        Assert.IsTrue(lista.Any(v => v.Id == v2.Id));
        Assert.IsFalse(lista.Any(v => v.Id == v3.Id));
    }
}
