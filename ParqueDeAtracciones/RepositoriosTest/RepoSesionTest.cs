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

        // Sesiones con LISTA de roles
        _sesion1 = new Sesion
        {
            Token = _token1,
            UsuarioId = _usuarioId1,
            Roles = new List<Rol> { new RolVisitante() }
        };

        _sesion2 = new Sesion
        {
            Token = _token2,
            UsuarioId = _usuarioId2,
            Roles = new List<Rol> { new RolVisitante() }
        };
    }

    [TestCleanup]
    public void Limpieza()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void Crear_CuandoSesionEsValida_EntoncesSePersisteYSePuedeObtenerPorToken()
    {
        // Act
        _repoSesion!.Crear(_sesion1!);
        Sesion obtenida = _repoSesion!.ObtenerPorToken(_token1);

        // Assert
        Assert.IsNotNull(obtenida);
        Assert.AreEqual(_sesion1!.UsuarioId, obtenida.UsuarioId);
        Assert.AreEqual(_sesion1.Token, obtenida.Token);

        // Con lista de roles
        Assert.IsNotNull(obtenida.Roles);
        Assert.IsTrue(obtenida.Roles.Any(r => r is RolVisitante || r.Nombre == "RolVisitante"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Crear_CuandoTokenYaExiste_EntoncesTiraExcepcion()
    {
        // Arrange
        _repoSesion!.Crear(_sesion1!);

        // Mismo token con otro usuario → no permitido
        var otraMismoToken = new Sesion
        {
            Token = _token1,
            UsuarioId = _usuarioId2,
            Roles = new List<Rol> { new RolVisitante() }
        };

        // Act
        _repoSesion!.Crear(otraMismoToken);
    }

    [TestMethod]
    public void ObtenerPorToken_CuandoNoExisteToken_RetornaNull()
    {
        // Arrange
        var tokenInexistente = Guid.NewGuid();

        // Act
        Sesion resultado = _repoSesion!.ObtenerPorToken(tokenInexistente);

        // Assert
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void ObtenerPorToken_CuandoExisteToken_RetornaSesionCorrecta()
    {
        // Arrange
        _repoSesion!.Crear(_sesion1!);

        // Act
        Sesion resultado = _repoSesion!.ObtenerPorToken(_token1);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(_sesion1!.UsuarioId, resultado.UsuarioId);
        Assert.AreEqual(_sesion1.Token, resultado.Token);

        // Y sus roles (requiere Include en el repo)
        Assert.IsNotNull(resultado.Roles);
        Assert.IsTrue(resultado.Roles.Any(r => r is RolVisitante || r.Nombre == "RolVisitante"));
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void Eliminar_CuandoSesionNoExiste_TiraExcepcion()
    {
        // Arrange
        var noPersistida = new Sesion
        {
            Token = Guid.NewGuid(),
            UsuarioId = _usuarioId1,
            Roles = new List<Rol> { new RolVisitante() }
        };

        // Act
        _repoSesion!.Eliminar(noPersistida);
    }

    [TestMethod]
    public void Eliminar_CuandoSesionExiste_EliminaCorrectamente()
    {
        // Arrange
        _repoSesion!.Crear(_sesion1!);

        // Act
        _repoSesion!.Eliminar(_sesion1!);

        // Assert
        Sesion resultado = _repoSesion!.ObtenerPorToken(_token1);
        Assert.IsNull(resultado);
    }
}
