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

    [TestMethod]
    public void ObtenerConfigEstrategiaActiva_CuandoNoHayConfig_RetornaNull()
    {
        var config = _repoPuntuacion!.ObtenerConfigEstrategiaActiva();

        Assert.IsNull(config);
    }

    [TestMethod]
    public void GuardarConfigEstrategiaActiva_PrimeraVez_CreaRegistroConIdUno()
    {
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "PorAtraccion",
            IdentificadorEstrategia = "default",
            ConfiguracionJson = "{ \"minPuntos\": 10 }",
            ActualizadoEn = DateTime.Now
        };

        _repoPuntuacion!.GuardarConfigEstrategiaActiva(config);

        var guardada = _contexto!.EstrategiaActivaConfigs.AsNoTracking().FirstOrDefault();

        Assert.IsNotNull(guardada);
        Assert.AreEqual(1, guardada!.Id);
        Assert.AreEqual("PorAtraccion", guardada.TipoEstrategia);
        Assert.AreEqual("default", guardada.IdentificadorEstrategia);
        Assert.AreEqual("{ \"minPuntos\": 10 }", guardada.ConfiguracionJson);
    }

    [TestMethod]
    public void GuardarConfigEstrategiaActiva_SegundaVez_ActualizaRegistroExistente()
    {
        var original = new EstrategiaActivaConfig
        {
            Id = 1,
            TipoEstrategia = "PorAtraccion",
            IdentificadorEstrategia = "default",
            ConfiguracionJson = "{ \"minPuntos\": 10 }",
            ActualizadoEn = new DateTime(2025, 10, 20)
        };
        _contexto!.EstrategiaActivaConfigs.Add(original);
        _contexto.SaveChanges();

        var nueva = new EstrategiaActivaConfig
        {
            TipoEstrategia = "PorEvento",
            IdentificadorEstrategia = "especial",
            ConfiguracionJson = "{ \"bonus\": 50 }",
            ActualizadoEn = DateTime.Now
        };

        _repoPuntuacion!.GuardarConfigEstrategiaActiva(nueva);

        var guardada = _contexto.EstrategiaActivaConfigs.AsNoTracking().First();

        Assert.AreEqual(1, guardada.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void GuardarConfigEstrategiaActiva_CuandoConfigEsNull_LanzaArgumentNullException()
    {
        _repoPuntuacion!.GuardarConfigEstrategiaActiva(null!);
    }
}
