using System.Data.Entity;
using DataAccess;
using DataAccess.Repositorios;
using Dominio;

namespace RepositoriosTest;

[TestClass]
public class RepoPuntuacionTest
{
    private InMemoryContextoSQLFactory? _contextFactory;
    private ContextoSQL? _contexto;
    private RepoPuntuacion? _repoPuntuacion;

    [TestInitialize]
    public void Inicializar()
    {
        _contextFactory = new InMemoryContextoSQLFactory();
        _contexto = _contextFactory.CreateContextoDB();
        _repoPuntuacion = new RepoPuntuacion(_contexto);
    }

    [TestCleanup]
    public void Limpieza()
    {
        _contexto?.Database.EnsureDeleted();
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_CuandoNoHayEstrategiaActiva_RetornaNull()
    {
        EstrategiaPuntuacion? respuesta = _repoPuntuacion!.ObtenerEstrategiaActiva();
        Assert.IsNull(respuesta);
    }

    [TestMethod]
    public void ObtenerEstrategiaACtiva_CuandoHayEstrategiaActiva_RetornaLaEstrategia()
    {
        var estrategia = new PuntuacionPorAtraccion();
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia);

        EstrategiaPuntuacion? result = _repoPuntuacion!.ObtenerEstrategiaActiva();

        Assert.IsNotNull(result);
        Assert.AreEqual(estrategia.Id, result.Id);
        Assert.IsInstanceOfType(result, typeof(PuntuacionPorAtraccion));
    }

    [TestMethod]
    public void ObtenerEstrategiaACtiva_CuandoSeCambioMuchasVEcesLaEstrategia_RetornaLaEstrategiaCorrecta()
    {
        var estrategia = new PuntuacionPorAtraccion();
        var estrategia2 = new PuntuacionPorEvento();
        var estrategia3 = new PuntuacionPorAtraccion();
        var estrategia4 = new PuntuacionPorEvento(30, 4.0);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia2);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia3);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia4);

        EstrategiaPuntuacion? result = _repoPuntuacion!.ObtenerEstrategiaActiva();

        Assert.IsNotNull(result);
        Assert.AreEqual(estrategia4.Id, result.Id);
        Assert.IsInstanceOfType(result, typeof(PuntuacionPorEvento));
        var ev = (PuntuacionPorEvento)result;
        Assert.AreEqual(30, ev.PuntosBase);
        Assert.AreEqual(4.0, ev.Multiplicador);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CambiarEstrategiaActiva_SiEstrategiaEsNull_TiraExcepticon()
    {
        _repoPuntuacion!.CambiarEstrategiaActiva(null!);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_SiEstrategiaEsValida_CambiaEstrategia()
    {
        var estrategia = new PuntuacionPorAtraccion();
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia);
        var result = _repoPuntuacion.ObtenerEstrategiaActiva();
        Assert.IsNotNull(result);
        Assert.AreEqual(estrategia.Id, result.Id);
        Assert.IsInstanceOfType(result, typeof(PuntuacionPorAtraccion));
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_SoloPuedeHaberComoMaximoUnaEstrategiaActiva()
    {
        var estrategia1 = new PuntuacionPorAtraccion();
        var estrategia2 = new PuntuacionPorEvento();
        var estrategia3 = new PuntuacionPorAtraccion();
        var estrategia4 = new PuntuacionPorEvento(30, 4.0);

        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia1);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia2);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia3);
        _repoPuntuacion!.CambiarEstrategiaActiva(estrategia4);

        EstrategiaPuntuacion? result = _repoPuntuacion!.ObtenerEstrategiaActiva();

        var total = _contexto!.EstrategiaActiva.Count();
        Assert.AreEqual(1, total);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result, typeof(PuntuacionPorEvento));
        var ev = (PuntuacionPorEvento)result;
        Assert.AreEqual(30, ev.PuntosBase);
        Assert.AreEqual(4.0, ev.Multiplicador);
    }

    [TestMethod]
    public void ObtenerSaldo_CuandoNoHayRegistro_RetornaCero()
    {
        var usuarioId = Guid.NewGuid();

        var total = _repoPuntuacion!.ObtenerSaldo(usuarioId);

        Assert.AreEqual(0, total);
    }

    [TestMethod]
    public void AgregarMovimiento_GuardaY_ObtenerHistorial_RetornaOrdenadoYFiltrado()
    {
        var usuarioId = Guid.NewGuid();
        var otroUsuario = Guid.NewGuid();

        var h1 = new PuntuacionHistorial
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            FechaHora = new DateTime(2025, 10, 20, 10, 0, 0),
            Origen = "Visita",
            Detalle = "Montaña Rusa",
            Puntos = 50,
            EstrategiaNombre = "PorAtraccion"
        };
        var h2 = new PuntuacionHistorial
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            FechaHora = new DateTime(2025, 10, 25, 12, 0, 0),
            Origen = "Canje",
            Detalle = "FastPass",
            Puntos = -100,
            EstrategiaNombre = "N/A"
        };
        var h3Otro = new PuntuacionHistorial
        {
            Id = Guid.NewGuid(),
            UsuarioId = otroUsuario,
            FechaHora = new DateTime(2025, 10, 26, 12, 0, 0),
            Origen = "Visita",
            Detalle = "Simulador",
            Puntos = 30,
            EstrategiaNombre = "PorAtraccion"
        };

        _repoPuntuacion!.AgregarMovimiento(h1);
        _repoPuntuacion.AgregarMovimiento(h2);
        _contexto!.PuntuacionHistorial.Add(h3Otro);
        _repoPuntuacion.GuardarCambios();
        var todos = _repoPuntuacion.ObtenerHistorial(usuarioId, null, null);
        Assert.AreEqual(2, todos.Count);
        Assert.AreEqual(h2.Id, todos[0].Id);
        Assert.AreEqual(h1.Id, todos[1].Id);
        var desde = new DateTime(2025, 10, 21, 0, 0, 0);
        var hasta = new DateTime(2025, 10, 26, 0, 0, 0);
        var filtrado = _repoPuntuacion.ObtenerHistorial(usuarioId, desde, hasta);

        Assert.AreEqual(1, filtrado.Count);
        Assert.AreEqual(h2.Id, filtrado[0].Id);
    }

    // ================== ObtenerSaldo ==================
    [TestMethod]
    public void ObtenerSaldo_CuandoUsuarioEsVisitante_RetornaSuPuntuacion()
    {
        var u = new Usuario("Juan", "Pérez", "jp@example.com", "Pass123!");
        var v = new RolVisitante(DateTime.UtcNow.AddYears(-20), "VIP") { Puntuacion = 120 };
        u.Roles.Add(v);
        _contexto!.Usuarios.Add(u);
        _contexto.SaveChanges();

        var total = _repoPuntuacion!.ObtenerSaldo(u.Nfc);

        Assert.AreEqual(120, total);
    }

    [TestMethod]
    public void ObtenerSaldo_CuandoUsuarioNoEsVisitante_RetornaCero()
    {
        var u = new Usuario("Ana", "García", "ana@example.com", "Pass123!");
        u.Roles.Add(new RolAdministrador());
        _contexto!.Usuarios.Add(u);
        _contexto.SaveChanges();

        var total = _repoPuntuacion!.ObtenerSaldo(u.Nfc);

        Assert.AreEqual(0, total);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ActualizarSaldo_CuandoUsuarioNoExiste_LanzaExcepcion()
    {
        _repoPuntuacion!.ActualizarSaldo(Guid.NewGuid(), 10);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ActualizarSaldo_CuandoUsuarioNoEsVisitante_LanzaExcepcion()
    {
        var u = new Usuario("Sofi", "López", "sofi@example.com", "Pass123!");
        u.Roles.Add(new RolAdministrador());
        _contexto!.Usuarios.Add(u);
        _contexto.SaveChanges();

        _repoPuntuacion!.ActualizarSaldo(u.Nfc, 99);
    }

    [TestMethod]
    public void ActualizarSaldo_CuandoUsuarioEsVisitante_ActualizaPuntuacion_Y_Persiste()
    {
        var u = new Usuario("Leo", "Martínez", "leo@example.com", "Pass123!");
        var v = new RolVisitante(DateTime.UtcNow.AddYears(-22), "VIP") { Puntuacion = 5 };
        u.Roles.Add(v);
        _contexto!.Usuarios.Add(u);
        _contexto.SaveChanges();

        _repoPuntuacion!.ActualizarSaldo(u.Nfc, 50);
        _repoPuntuacion.GuardarCambios();

        var recargado = _contexto!.Usuarios
            .Include(x => x.Roles)
            .First(x => x.Nfc == u.Nfc);

        var visit = recargado.Roles.OfType<RolVisitante>().First();
        Assert.AreEqual(50, visit.Puntuacion);
    }

    [TestMethod]
    public void ActualizarSaldo_Y_AgregarMovimiento_QuedanConsistentes()
    {
        var u = new Usuario("Mar", "Suárez", "mar@example.com", "Pass123!");
        var v = new RolVisitante(DateTime.UtcNow.AddYears(-21), "VIP") { Puntuacion = 40 };
        u.Roles.Add(v);
        _contexto!.Usuarios.Add(u);
        _contexto.SaveChanges();

        _repoPuntuacion!.ActualizarSaldo(u.Nfc, 25);
        _repoPuntuacion.AgregarMovimiento(new PuntuacionHistorial
        {
            Id = Guid.NewGuid(),
            UsuarioId = u.Nfc,
            FechaHora = new DateTime(2025, 10, 27, 12, 0, 0),
            Origen = "Canje",
            Detalle = "Recompensa X",
            Puntos = -15,
            EstrategiaNombre = "N/A"
        });
        _repoPuntuacion.GuardarCambios();

        var saldo = _repoPuntuacion.ObtenerSaldo(u.Nfc);
        Assert.AreEqual(25, saldo);

        var hist = _repoPuntuacion.ObtenerHistorial(u.Nfc, null, null);
        Assert.AreEqual(1, hist.Count);
        Assert.AreEqual(-15, hist[0].Puntos);
        Assert.AreEqual("Canje", hist[0].Origen);
    }
}
