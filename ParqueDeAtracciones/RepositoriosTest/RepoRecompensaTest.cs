using System.Data.Entity;
using DataAccess;
using DataAccess.Repositorios;
using Dominio;

namespace RepositoriosTest;
[TestClass]
public class RepoRecompensaTest
{
    private InMemoryContextoSQLFactory? _contextFactory;
    private ContextoSQL? _contexto;
    private RepoRecompensa? _repo;

    private Recompensa _r1 = null!;
    private Recompensa _r2 = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _contextFactory = new InMemoryContextoSQLFactory();
        _contexto = _contextFactory.CreateContextoDB();
        _repo = new RepoRecompensa(_contexto);

        _r1 = new Recompensa
        {
            Id = Guid.NewGuid(),
            Nombre = "FastPass",
            Descripcion = "Acceso prioritario",
            CostoPuntos = 100,
            CantidadDisponible = 10,
            NivelMembresiaRequerido = "VIP"
        };

        _r2 = new Recompensa
        {
            Id = Guid.NewGuid(),
            Nombre = "Combo Snacks",
            Descripcion = "Pop + Nachos",
            CostoPuntos = 80,
            CantidadDisponible = 5,
            NivelMembresiaRequerido = null
        };
    }

    [TestCleanup]
    public void Limpieza()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AgregarRecompensa_CuandoValida_AgregaYRetornaId()
    {
        var id = _repo!.AgregarRecompensa(_r1);

        Assert.AreEqual(_r1.Id, id);
        var enDb = _contexto!.Recompensas.AsNoTracking().FirstOrDefault(x => x.Id == id);
        Assert.IsNotNull(enDb);
        Assert.AreEqual("FastPass", enDb!.Nombre);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AgregarRecompensa_CuandoYaExisteMismoId_TiraExcepcion()
    {
        _repo!.AgregarRecompensa(_r1);
        _repo!.AgregarRecompensa(_r1);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AgregarRecompensa_CuandoNombreEnUso_TiraExcepcion()
    {
        _repo!.AgregarRecompensa(_r1);
        var otra = new Recompensa
        {
            Id = Guid.NewGuid(),
            Nombre = _r1.Nombre,
            Descripcion = "Otra desc",
            CostoPuntos = 150,
            CantidadDisponible = 2,
            NivelMembresiaRequerido = null
        };
        _repo!.AgregarRecompensa(otra);
    }

    [TestMethod]
    public void NombreEnUso_CuandoNoEstaEnUso_False()
    {
        var r = _repo!.NombreEnUso("Inexistente");
        Assert.IsFalse(r);
    }

    [TestMethod]
    public void NombreEnUso_CuandoEstaEnUso_True()
    {
        _repo!.AgregarRecompensa(_r1);
        var r = _repo!.NombreEnUso("FastPass");
        Assert.IsTrue(r);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ObtenerRecompensa_CuandoNoExiste_TiraExcepcion()
    {
        _repo!.ObtenerRecompensa(Guid.NewGuid());
    }

    [TestMethod]
    public void ObtenerRecompensa_CuandoExiste_RetornaEntidad()
    {
        var id = _repo!.AgregarRecompensa(_r1);
        var got = _repo.ObtenerRecompensa(id);

        Assert.IsNotNull(got);
        Assert.AreEqual(_r1.Id, got!.Id);
        Assert.AreEqual(_r1.Nombre, got.Nombre);
        Assert.AreEqual(_r1.Descripcion, got.Descripcion);
        Assert.AreEqual(_r1.CostoPuntos, got.CostoPuntos);
        Assert.AreEqual(_r1.CantidadDisponible, got.CantidadDisponible);
        Assert.AreEqual(_r1.NivelMembresiaRequerido, got.NivelMembresiaRequerido);
    }

    [TestMethod]
    public void ModificarRecompensa_CuandoExiste_ModificaCorrectamente()
    {
        var id = _repo!.AgregarRecompensa(_r1);

        var nueva = new Recompensa
        {
            Nombre = "FastPass Plus",
            Descripcion = "Acceso prioritario + asientos preferenciales",
            CostoPuntos = 150,
            CantidadDisponible = 7,
            NivelMembresiaRequerido = "VIP"
        };

        _repo.ModificarRecompensa(id, nueva);

        var reloaded = _repo.ObtenerRecompensa(id);
        Assert.AreEqual("FastPass Plus", reloaded!.Nombre);
        Assert.AreEqual("Acceso prioritario + asientos preferenciales", reloaded.Descripcion);
        Assert.AreEqual(150, reloaded.CostoPuntos);
        Assert.AreEqual(7, reloaded.CantidadDisponible);
        Assert.AreEqual("VIP", reloaded.NivelMembresiaRequerido);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ModificarRecompensa_CuandoNoExiste_TiraExcepcion()
    {
        _repo!.ModificarRecompensa(Guid.NewGuid(), _r1);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarRecompensa_CuandoNuevoNombreYaExiste_TiraExcepcion()
    {
        _repo!.AgregarRecompensa(_r1);
        var id2 = _repo!.AgregarRecompensa(_r2);
        var mod = new Recompensa
        {
            Nombre = _r1.Nombre, // colisiona con r1
            Descripcion = _r2.Descripcion,
            CostoPuntos = _r2.CostoPuntos,
            CantidadDisponible = _r2.CantidadDisponible,
            NivelMembresiaRequerido = _r2.NivelMembresiaRequerido
        };

        _repo.ModificarRecompensa(id2, mod);
    }

    [TestMethod]
    public void GuardarCambios_PersisteCambiosTrackeados()
    {
        var id = _repo!.AgregarRecompensa(_r1);
        var tracked = _contexto!.Recompensas.First(r => r.Id == id);
        tracked.CantidadDisponible = 999;

        _repo.GuardarCambios();

        var after = _repo.ObtenerRecompensa(id);
        Assert.AreEqual(999, after!.CantidadDisponible);
    }

    [TestMethod]
    public void ObtenerRecompensas_CuandoNoHay_RetornaListaVacia()
    {
        // Arrange: base en memoria recién creada, sin inserts

        // Act
        var lista = _repo!.ObtenerRecompensas();

        // Assert
        Assert.IsNotNull(lista);
        Assert.AreEqual(0, lista.Count);
    }

    [TestMethod]
    public void ObtenerRecompensas_CuandoExisten_RetornaTodasOrdenadasPorNombre()
    {
        _repo!.AgregarRecompensa(_r1);
        _repo!.AgregarRecompensa(_r2);
        var lista = _repo.ObtenerRecompensas();
        Assert.IsNotNull(lista);
        Assert.AreEqual(2, lista.Count);
        Assert.AreEqual("Combo Snacks", lista[0].Nombre);
        Assert.AreEqual("FastPass", lista[1].Nombre);
        var fastPass = lista.First(r => r.Nombre == "FastPass");
        Assert.AreEqual(_r1.Descripcion, fastPass.Descripcion);
        Assert.AreEqual(_r1.CostoPuntos, fastPass.CostoPuntos);
        Assert.AreEqual(_r1.CantidadDisponible, fastPass.CantidadDisponible);
        Assert.AreEqual(_r1.NivelMembresiaRequerido, fastPass.NivelMembresiaRequerido);
    }
}
