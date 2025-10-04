using DataAccess;
using DataAccess.Repositorios;
using Dominio;

namespace RepositoriosTest;

[TestClass]
public class RepoSesionTest
{
    private InMemoryContextoSQLFactory? _contextFactory;
    private ContextoSQL? _contexto;
    private RepoSesion? _repoSesion;

    private Sesion? _sesion1;
    private Sesion? _sesion2;
    private Guid _token1;
    private Guid _token2;

    // ===== Campos definidos afuera; valores en TestInitialize =====
    private Guid _usuarioId1;
    private Guid _usuarioId2;

    [TestInitialize]
    public void Inicializar()
    {
        _contextFactory = new InMemoryContextoSQLFactory();
        _contexto = _contextFactory.CreateContextoDB();
        _repoSesion = new RepoSesion(_contexto);

        _usuarioId1 = Guid.NewGuid();
        _usuarioId2 = Guid.NewGuid();
        _token1 = Guid.NewGuid();
        _token2 = Guid.NewGuid();

        _sesion1 = new Sesion(_usuarioId1, new RolVisitante()) { Token = _token1 };
        _sesion2 = new Sesion(_usuarioId2, new RolVisitante()) { Token = _token2 };
    }

    [TestCleanup]
    public void Limpieza()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void Crear_CuandoSesionEsValida_EntoncesSePersisteYSePuedeObtenerPorToken()
    {
        _repoSesion!.Crear(_sesion1!);

        Sesion obtenida = _repoSesion!.ObtenerPorToken(_token1);

        Assert.IsNotNull(obtenida);
        Assert.AreEqual(_sesion1!.UsuarioId, obtenida.UsuarioId);
        Assert.AreEqual(_sesion1.Token, obtenida.Token);
        Assert.IsInstanceOfType(obtenida.RolPrincipal, typeof(RolVisitante));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Crear_CuandoTokenYaExiste_EntoncesTiraExcepcion()
    {
        _repoSesion!.Crear(_sesion1!);

        // Mismo token con otro usuario → no permitido
        var otraMismoToken = new Sesion(_usuarioId2, new RolVisitante()) { Token = _token1 };
        _repoSesion!.Crear(otraMismoToken);
    }

    [TestMethod]
    public void ObtenerPorToken_CuandoNoExisteToken_RetornaNull()
    {
        var tokenInexistente = Guid.NewGuid();

        Sesion resultado = _repoSesion!.ObtenerPorToken(tokenInexistente);

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void ObtenerPorToken_CuandoExisteToken_RetornaSesionCorrecta()
    {
        _repoSesion!.Crear(_sesion1!);

        Sesion resultado = _repoSesion!.ObtenerPorToken(_token1);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(_sesion1!.UsuarioId, resultado.UsuarioId);
        Assert.AreEqual(_sesion1.Token, resultado.Token);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void Eliminar_CuandoSesionNoExiste_TiraExcepcion()
    {
        var noPersistida = new Sesion(_usuarioId1, new RolVisitante()) { Token = Guid.NewGuid() };

        _repoSesion!.Eliminar(noPersistida);
    }

    [TestMethod]
    public void Eliminar_CuandoSesionExiste_EliminaCorrectamente()
    {
        _repoSesion!.Crear(_sesion1!);

        _repoSesion!.Eliminar(_sesion1!);

        Sesion resultado = _repoSesion!.ObtenerPorToken(_token1);
        Assert.IsNull(resultado);
    }
}
