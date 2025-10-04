using DataAccess;
using DataAccess.Repositorios;
using Dominio;

namespace RepositoriosTest;

[TestClass]
public class RepoUsuarioTest
{
    private string? _apellido1;
    private string? _apellido2;
    private InMemoryContextoSQLFactory? _contextFactory;
    private ContextoSQL? _contexto;
    private string? _correo1;
    private string? _correo2;

    // ===== Campos de datos (definidos afuera, valores en TestInitialize) =====
    private string? _nombre1;

    private string? _nombre2;
    private string? _pass1;
    private string? _pass2;
    private RepoUsuario? _repoUsuario;

    private Usuario? _u1;
    private Usuario? _u2;

    [TestInitialize]
    public void Inicializar()
    {
        _contextFactory = new InMemoryContextoSQLFactory();
        _contexto = _contextFactory.CreateContextoDB();
        _repoUsuario = new RepoUsuario(_contexto);

        _nombre1 = "Ana";
        _apellido1 = "Perez";
        _correo1 = "ana@x.com";
        _pass1 = "Passw0rd!";

        _nombre2 = "Juan";
        _apellido2 = "Lopez";
        _correo2 = "juan@x.com";
        _pass2 = "Secr3to!";

        _u1 = new Usuario(_nombre1!, _apellido1!, _correo1!, _pass1!);
        _u2 = new Usuario(_nombre2!, _apellido2!, _correo2!, _pass2!);
    }

    [TestCleanup]
    public void Limpieza()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void CrearUsuario_CuandoEsValido_AgregaYDevuelveId()
    {
        Guid id = _repoUsuario!.CrearUsuario(_u1!);

        Assert.AreEqual(_u1!.Nfc, id);

        List<Usuario> todos = _repoUsuario.ObtenerUsuarios();
        Assert.IsNotNull(todos);
        Assert.AreEqual(1, todos.Count);
        Assert.AreEqual(_u1.Nfc, todos.First().Nfc);
        Assert.AreEqual(_u1.Correo, todos.First().Correo);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CrearUsuario_CuandoYaExisteMismoId_TiraExcepcion()
    {
        _repoUsuario!.CrearUsuario(_u1!);
        _repoUsuario!.CrearUsuario(_u1!);
    }

    [TestMethod]
    public void ObtenerUsuarios_CuandoNoHayUsuarios_DevuelveListaVacia()
    {
        List<Usuario> respuesta = _repoUsuario!.ObtenerUsuarios();
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(0, respuesta.Count);
    }

    [TestMethod]
    public void ObtenerUsuarios_CuandoHayUsuarios_RetornaListaConUsuarios()
    {
        _repoUsuario!.CrearUsuario(_u1!);
        _repoUsuario!.CrearUsuario(_u2!);

        List<Usuario> respuesta = _repoUsuario!.ObtenerUsuarios();
        Assert.AreEqual(2, respuesta.Count);
        Assert.IsTrue(respuesta.Any(u => u.Nfc == _u1!.Nfc));
        Assert.IsTrue(respuesta.Any(u => u.Nfc == _u2!.Nfc));
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ObtenerUsuarioPorID_CuandoNoExiste_TiraExcepcion()
    {
        _repoUsuario!.ObtenerUsuarioPorID(Guid.NewGuid());
    }

    [TestMethod]
    public void ObtenerUsuarioPorID_CuandoExiste_RetornaConDatosCorrectos()
    {
        _repoUsuario!.CrearUsuario(_u1!);

        Usuario resultado = _repoUsuario!.ObtenerUsuarioPorID(_u1!.Nfc);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(_u1!.Nfc, resultado.Nfc);
        Assert.AreEqual(_u1!.Nombre, resultado.Nombre);
        Assert.AreEqual(_u1!.Apellido, resultado.Apellido);
        Assert.AreEqual(_u1!.Correo, resultado.Correo);
        Assert.AreEqual(_u1!.Contrasena, resultado.Contrasena);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void EliminarUsuario_CuandoNoExiste_TiraExcepcion()
    {
        _repoUsuario!.EliminarUsuario(Guid.NewGuid());
    }

    [TestMethod]
    public void EliminarUsuario_CuandoExiste_EliminaCorrectamente()
    {
        _repoUsuario!.CrearUsuario(_u1!);

        _repoUsuario!.EliminarUsuario(_u1!.Nfc);

        List<Usuario> lista = _repoUsuario!.ObtenerUsuarios();
        Assert.IsNotNull(lista);
        Assert.AreEqual(0, lista.Count);
    }

    [TestMethod]
    public void EmailEnUso_CuandoNoEstaEnUso_RetornaFalse()
    {
        var r = _repoUsuario!.EmailEnUso("libre@dom.com");
        Assert.IsFalse(r);
    }

    [TestMethod]
    public void EmailEnUso_CuandoEstaEnUso_RetornaTrue()
    {
        _repoUsuario!.CrearUsuario(_u1!);

        var r = _repoUsuario!.EmailEnUso(_correo1!);
        Assert.IsTrue(r);
    }

    [TestMethod]
    public void ExisteUsuario_CuandoNoExiste_RetornaFalse()
    {
        var r = _repoUsuario!.ExisteUsuario(Guid.NewGuid());
        Assert.IsFalse(r);
    }

    [TestMethod]
    public void ExisteUsuario_CuandoExiste_RetornaTrue()
    {
        _repoUsuario!.CrearUsuario(_u1!);

        var r = _repoUsuario!.ExisteUsuario(_u1!.Nfc);
        Assert.IsTrue(r);
    }

    [TestMethod]
    public void ModificarUsuario_CuandoExiste_ActualizaCampos()
    {
        _repoUsuario!.CrearUsuario(_u1!);

        var modificado = new Usuario("Carla", "Suarez", "carla@x.com", "Nuev4Pass!");
        _repoUsuario!.ModificarUsuario(_u1!.Nfc, modificado);

        Usuario result = _repoUsuario!.ObtenerUsuarioPorID(_u1!.Nfc);
        Assert.AreEqual("Carla", result.Nombre);
        Assert.AreEqual("Suarez", result.Apellido);
        Assert.AreEqual("carla@x.com", result.Correo);
        Assert.AreEqual("Nuev4Pass!", result.Contrasena);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarUsuario_CuandoCorreoYaEnUso_TiraExcepcion()
    {
        _repoUsuario!.CrearUsuario(_u1!);
        _repoUsuario!.CrearUsuario(_u2!);

        // Intentar cambiar el correo del usuario1 a uno que ya usa usuario2
        var modificado = new Usuario(_u1!.Nombre!, _u1!.Apellido!, _correo2!, _u1!.Contrasena!);
        _repoUsuario!.ModificarUsuario(_u1!.Nfc, modificado);
    }
}
