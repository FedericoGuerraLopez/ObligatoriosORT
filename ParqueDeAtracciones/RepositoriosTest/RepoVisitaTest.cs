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

    [TestMethod]
    public void ObtenerEntre_CuandoHayVisitasEnElRango_DevuelveSoloLasDelRango()
    {
        // Arrange
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        var visitas = new List<Visita>
        {
            new()
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                AtraccionId = atraccionId,
                FechaVisita = new DateTime(2025, 01, 01)
            },
            new()
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                AtraccionId = atraccionId,
                FechaVisita = new DateTime(2025, 01, 05)
            },
            new()
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                AtraccionId = atraccionId,
                FechaVisita = new DateTime(2025, 02, 01)
            }
        };

        _contexto.Visitas.AddRange(visitas);
        _contexto.SaveChanges();

        var desde = new DateTime(2025, 01, 01);
        var hasta = new DateTime(2025, 01, 31);

        // Act
        List<Visita> result = _repoVisita.ObtenerEntre(desde, hasta);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count, "Deben devolverse solo las visitas dentro del rango.");
        Assert.IsTrue(result.All(v => v.FechaVisita >= desde && v.FechaVisita <= hasta));
    }

    [TestMethod]
    public void ObtenerEntre_CuandoNoHayVisitasEnElRango_DevuelveListaVacia()
    {
        // Arrange
        var visitas = new List<Visita>
        {
            new() { Id = Guid.NewGuid(), FechaVisita = new DateTime(2024, 12, 31) },
            new() { Id = Guid.NewGuid(), FechaVisita = new DateTime(2025, 02, 02) }
        };

        _contexto.Visitas.AddRange(visitas);
        _contexto.SaveChanges();

        var desde = new DateTime(2025, 01, 01);
        var hasta = new DateTime(2025, 01, 31);

        // Act
        List<Visita> result = _repoVisita.ObtenerEntre(desde, hasta);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count, "Debe devolver lista vacía si no hay visitas en el rango.");
    }

    [TestMethod]
    public void ObtenerEntre_CuandoFechasCoincidenExactamenteConVisita_DevuelveLasCoincidentes()
    {
        // Arrange
        var fechaExacta = new DateTime(2025, 03, 15);
        var visitaExacta = new Visita { Id = Guid.NewGuid(), FechaVisita = fechaExacta };

        _contexto.Visitas.Add(visitaExacta);
        _contexto.SaveChanges();

        var desde = new DateTime(2025, 03, 15);
        var hasta = new DateTime(2025, 03, 15);

        // Act
        List<Visita> result = _repoVisita.ObtenerEntre(desde, hasta);

        // Assert
        Assert.AreEqual(1, result.Count, "Debe incluir la visita que cae exactamente en los límites del rango.");
        Assert.AreEqual(fechaExacta, result.First().FechaVisita);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Actualizar_CuandoVisitaEsNull_EntoncesLanzaArgumentNullException()
    {
        // Act
        _repoVisita!.Actualizar(null!);
    }

    [TestMethod]
    public void ExisteVisitaActiva_CuandoHayVisitaSinSalida_EntoncesRetornaTrue()
    {
        // Arrange: visita activa (Salio = false por defecto)
        _visita1!.Salio = false;
        _repoVisita!.Crear(_visita1);

        // Act
        var existe = _repoVisita.ExisteVisitaActiva(_visita1.UsuarioId, _visita1.AtraccionId);

        // Assert
        Assert.IsTrue(existe, "Debe indicar que existe una visita activa para ese usuario/atracción.");
    }

    [TestMethod]
    public void ExisteVisitaActiva_CuandoNoHayVisitas_EntoncesRetornaFalse()
    {
        // Arrange: no inserto nada para ese par usuario/atracción
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        // Act
        var existe = _repoVisita!.ExisteVisitaActiva(usuarioId, atraccionId);

        // Assert
        Assert.IsFalse(existe, "Sin visitas creadas no debe existir visita activa.");
    }

    [TestMethod]
    public void Actualizar_CuandoSeModificaLaVisita_EntoncesPersisteLosCambios()
    {
        var id = _repoVisita!.Crear(_visita1!);

        _visita1!.Puntuacion = 50;
        _visita1.Salio = true;

        _repoVisita.Actualizar(_visita1);

        var actualizada = _repoVisita.ObtenerPorId(id);
        Assert.AreEqual(50, actualizada.Puntuacion);
        Assert.IsTrue(actualizada.Salio);
    }

    [TestMethod]
    public void ExisteVisitaActiva_CuandoLaUnicaVisitaTieneSalida_EntoncesRetornaFalse()
    {
        _visita1!.Salio = false;
        _repoVisita!.Crear(_visita1);

        _visita1.Salio = true;
        _repoVisita.Actualizar(_visita1);

        var existe = _repoVisita.ExisteVisitaActiva(_visita1.UsuarioId, _visita1.AtraccionId);

        Assert.IsFalse(existe);
    }
}
