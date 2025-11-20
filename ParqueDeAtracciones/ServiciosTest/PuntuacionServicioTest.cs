using DataAccess;
using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;
using Servicios.Interfaces;

namespace ServiciosTest;

[TestClass]
public class PuntuacionServicioTest
{
    private static Mock<IRepoPuntuacion> _puntuacionRepositorio = null!;
    private static Mock<IUsuarioServicio> _usuarioServicio = null!;
    private static Mock<IFechaHoraServicio> _reloj = null!;
    private static Mock<IEstrategiaLogic> _estrategiaLogic = null!;
    private static Mock<IAtraccionServicio> _atraccionServicio = null!;

    private int _aforoActual;
    private Atraccion? _atraccion;
    private int _capacidadMaxima;
    private string? _descripcion;
    private int _edadMinima;
    private string? _nombreAtraccion;
    private PuntuacionServicio _puntuacionServicio = null!;
    private string? _tipoMontana;
    private Usuario _usuario = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _puntuacionRepositorio = new Mock<IRepoPuntuacion>(MockBehavior.Strict);
        _usuarioServicio = new Mock<IUsuarioServicio>(MockBehavior.Strict);
        _reloj = new Mock<IFechaHoraServicio>(MockBehavior.Strict);
        _estrategiaLogic = new Mock<IEstrategiaLogic>(MockBehavior.Strict);
        _atraccionServicio = new Mock<IAtraccionServicio>(MockBehavior.Strict);

        _puntuacionServicio = new PuntuacionServicio(
            _puntuacionRepositorio.Object,
            _usuarioServicio.Object,
            _reloj.Object,
            _estrategiaLogic.Object,
            _atraccionServicio.Object);

        _nombreAtraccion = "Salton en el End";
        _tipoMontana = "Montaña rusa";
        _edadMinima = 18;
        _capacidadMaxima = 15;
        _aforoActual = 5;
        _descripcion = "Montaña rusa de minecraft";

        _atraccion = new Atraccion(_nombreAtraccion, _tipoMontana, _edadMinima, _aforoActual, _capacidadMaxima,
            _descripcion);

        _usuario = new Usuario();
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_CuandoEstrategiaEsNull_TiraExcepcion()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _puntuacionServicio.CambiarEstrategiaActiva(null!));
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_EstrategiaPorAtraccion_GuardaConfigCorrectamente()
    {
        var estrategia = new PuntuacionPorAtraccion();
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        _puntuacionRepositorio.Setup(r => r.GuardarConfigEstrategiaActiva(It.Is<EstrategiaActivaConfig>(c =>
            c.TipoEstrategia == "PorAtraccion" &&
            c.IdentificadorEstrategia == "PorAtraccion")));

        _puntuacionServicio.CambiarEstrategiaActiva(estrategia);

        _puntuacionRepositorio.Verify(r => r.GuardarConfigEstrategiaActiva(It.IsAny<EstrategiaActivaConfig>()),
            Times.Once);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_EstrategiaPorEvento_GuardaConfigCorrectamente()
    {
        var estrategia = new PuntuacionPorEvento();
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        _puntuacionRepositorio.Setup(r => r.GuardarConfigEstrategiaActiva(It.Is<EstrategiaActivaConfig>(c =>
            c.TipoEstrategia == "PorEvento" &&
            c.IdentificadorEstrategia == "PorEvento")));

        _puntuacionServicio.CambiarEstrategiaActiva(estrategia);

        _puntuacionRepositorio.Verify(r => r.GuardarConfigEstrategiaActiva(It.IsAny<EstrategiaActivaConfig>()),
            Times.Once);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_EstrategiaPorCombo_GuardaConfigConJson()
    {
        var atracciones = new List<Atraccion> { _atraccion! };
        var estrategia = new PuntuacionPorCombo(120, 15, atracciones);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        _puntuacionRepositorio.Setup(r => r.GuardarConfigEstrategiaActiva(It.Is<EstrategiaActivaConfig>(c =>
            c.TipoEstrategia == "PorCombo" &&
            c.ConfiguracionJson != null)));

        _puntuacionServicio.CambiarEstrategiaActiva(estrategia);

        _puntuacionRepositorio.Verify(r => r.GuardarConfigEstrategiaActiva(
            It.Is<EstrategiaActivaConfig>(c => c.ConfiguracionJson != null)), Times.Once);
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_CuandoNoExisteConfig_RetornaEstrategiaDefault()
    {
        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva())
            .Returns((EstrategiaActivaConfig?)null);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        EstrategiaPuntuacion resultado = _puntuacionServicio.ObtenerEstrategiaActiva();

        Assert.IsNotNull(resultado);
        Assert.IsInstanceOfType(resultado, typeof(PuntuacionPorAtraccion));
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_ConfigPorAtraccion_RetornaEstrategiaCorrecta()
    {
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "PorAtraccion",
            IdentificadorEstrategia = "PorAtraccion"
        };
        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        var resultado = _puntuacionServicio.ObtenerEstrategiaActiva();

        Assert.IsInstanceOfType(resultado, typeof(PuntuacionPorAtraccion));
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_ConfigPorEvento_RetornaEstrategiaCorrecta()
    {
        var config = new EstrategiaActivaConfig { TipoEstrategia = "PorEvento", IdentificadorEstrategia = "PorEvento" };
        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        var resultado = _puntuacionServicio.ObtenerEstrategiaActiva();

        Assert.IsInstanceOfType(resultado, typeof(PuntuacionPorEvento));
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_UsaCache_NoLlamaRepoSegundaVez()
    {
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "PorAtraccion",
            IdentificadorEstrategia = "PorAtraccion"
        };
        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        _puntuacionServicio.ObtenerEstrategiaActiva();
        _puntuacionServicio.ObtenerEstrategiaActiva();

        _puntuacionRepositorio.Verify(r => r.ObtenerConfigEstrategiaActiva(), Times.Once);
    }

    [TestMethod]
    public void OtorgarPuntos_UsaEstrategiaActivaYRetornaValor()
    {
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "PorAtraccion",
            IdentificadorEstrategia = "PorAtraccion"
        };
        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        var puntos = _puntuacionServicio.OtorgarPuntos(_atraccion!, _usuario);

        Assert.IsTrue(puntos > 0);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_Plugin_GuardaConfigConTypeFullName()
    {
        var mockPlugin = new Mock<EstrategiaPuntuacion>();
        mockPlugin.SetupGet(e => e.Nombre).Returns("PluginTest");

        var plugin = mockPlugin.Object;

        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);
        _puntuacionRepositorio.Setup(r => r.GuardarConfigEstrategiaActiva(It.IsAny<EstrategiaActivaConfig>()));

        _puntuacionServicio.CambiarEstrategiaActiva(plugin);

        _puntuacionRepositorio.Verify(r => r.GuardarConfigEstrategiaActiva(
            It.Is<EstrategiaActivaConfig>(c => c.IdentificadorEstrategia.Contains("."))), Times.Once);
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_ConfigPlugin_CargaDesdeEstrategiaLogic()
    {
        var mockPlugin = new Mock<EstrategiaPuntuacion>();
        mockPlugin.SetupGet(e => e.Nombre).Returns("TestPlugin");
        mockPlugin.Setup(e => e.ConfigurarProveedorFecha(It.IsAny<Func<DateTime>>()));
        var pluginInstance = mockPlugin.Object;
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "Plugin",
            IdentificadorEstrategia = pluginInstance.GetType().FullName!
        };

        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);
        _estrategiaLogic.Setup(e => e.GetAllEstrategias())
            .Returns([pluginInstance]);

        var resultado = _puntuacionServicio.ObtenerEstrategiaActiva();

        Assert.IsNotNull(resultado);
        Assert.AreEqual(pluginInstance, resultado);
        _estrategiaLogic.Verify(e => e.GetAllEstrategias(), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ObtenerEstrategiaActiva_PluginNoEncontrado_TiraExcepcion()
    {
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "Plugin",
            IdentificadorEstrategia = "Namespace.PluginInexistente"
        };

        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);
        _estrategiaLogic.Setup(e => e.GetAllEstrategias())
            .Returns([]);

        _puntuacionServicio.ObtenerEstrategiaActiva();
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_ConfigPorCombo_ReconstruyeDesdeJson()
    {
        var atraccionId = Guid.NewGuid();
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "PorCombo",
            IdentificadorEstrategia = "PorCombo",
            ConfiguracionJson = $@"{{
                ""PuntosBonificacion"": 150,
                ""VentanaMinutos"": 20,
                ""AtraccionesIds"": [""{atraccionId}""]
            }}"
        };

        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);
        _atraccionServicio.Setup(a => a.ObtenerAtraccion(atraccionId)).Returns(_atraccion!);

        var resultado = _puntuacionServicio.ObtenerEstrategiaActiva();

        Assert.IsInstanceOfType(resultado, typeof(PuntuacionPorCombo));
        var combo = (PuntuacionPorCombo)resultado;
        Assert.AreEqual(150, combo.PuntosBonificacion);
        Assert.AreEqual(20, combo.VentanaMinutos);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ObtenerEstrategiaActiva_ConfigPorComboSinJson_TiraExcepcion()
    {
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "PorCombo",
            IdentificadorEstrategia = "PorCombo",
            ConfiguracionJson = null
        };

        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        _puntuacionServicio.ObtenerEstrategiaActiva();
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_ConfiguraProveedorFecha()
    {
        var mockEstrategia = new Mock<EstrategiaPuntuacion>();
        mockEstrategia.Setup(e => e.ConfigurarProveedorFecha(It.IsAny<Func<DateTime>>()));

        _reloj.Setup(r => r.ObtenerAhora()).Returns(new DateTime(2025, 11, 15, 19, 0, 0));
        _puntuacionRepositorio.Setup(r => r.GuardarConfigEstrategiaActiva(It.IsAny<EstrategiaActivaConfig>()));

        _puntuacionServicio.CambiarEstrategiaActiva(mockEstrategia.Object);

        mockEstrategia.Verify(e => e.ConfigurarProveedorFecha(It.IsAny<Func<DateTime>>()), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ObtenerSaldo_SiUsuarioNoExiste_TiraExcepcion()
    {
        var idUsuario = Guid.NewGuid();

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(idUsuario))
            .Throws(new InvalidOperationException("El usuario con ID no existe"));

        _puntuacionServicio.ObtenerSaldo(idUsuario);
    }

    [TestMethod]
    public void ObtenerSaldo_LlamaCorrectamenteAlUsuarioYRepo_RetornaSaldoEsperado()
    {
        var idUsuario = Guid.NewGuid();

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(idUsuario))
            .Returns(new Usuario("Juan", "Perez", "jp@correo.com", "Clave123!"));

        _puntuacionRepositorio.Setup(r => r.ObtenerSaldo(idUsuario)).Returns(100);

        var total = _puntuacionServicio.ObtenerSaldo(idUsuario);

        Assert.AreEqual(100, total);

        _usuarioServicio.Verify(s => s.ObtenerUsuarioPorID(idUsuario), Times.Once);
        _puntuacionRepositorio.Verify(r => r.ObtenerSaldo(idUsuario), Times.Once);
        _usuarioServicio.VerifyNoOtherCalls();
        _puntuacionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ObtenerHistorial_SiUsuarioNoExiste_TiraExcepcion()
    {
        var idUsuario = Guid.NewGuid();

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(idUsuario))
            .Throws(new InvalidOperationException("El usuario con ID no existe"));

        _puntuacionServicio.ObtenerHistorial(idUsuario, null, null);
    }

    [TestMethod]
    public void ObtenerHistorial_LlamaCorrectamenteAlUsuarioYRepo_RetornaLista()
    {
        var idUsuario = Guid.NewGuid();
        var historial = new List<PuntuacionHistorial> { new PuntuacionHistorial() };

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(idUsuario))
            .Returns(new Usuario("Juan", "Perez", "jp@correo.com", "Clave123!"));

        _puntuacionRepositorio.Setup(r => r.ObtenerHistorial(idUsuario, null, null))
            .Returns(historial);

        var resultado = _puntuacionServicio.ObtenerHistorial(idUsuario, null, null);

        Assert.AreEqual(1, resultado.Count);
        _usuarioServicio.Verify(s => s.ObtenerUsuarioPorID(idUsuario), Times.Once);
        _puntuacionRepositorio.Verify(r => r.ObtenerHistorial(idUsuario, null, null), Times.Once);
        _usuarioServicio.VerifyNoOtherCalls();
        _puntuacionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void RegistrarEvento_SiUsuarioNoExiste_TiraInvalidOperation()
    {
        var userId = Guid.NewGuid();

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(userId))
            .Throws(new InvalidOperationException("El usuario con ID no existe"));

        _puntuacionServicio.RegistrarEvento(
            userId,
            origen: "X",
            detalle: "Y",
            puntos: 10,
            estrategiaNombre: "Z");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void RegistrarEvento_PuntosCero_TiraArgumentException()
    {
        var userId = Guid.NewGuid();

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(userId))
            .Returns(new Usuario("A", "B", "a@b.com", "Aa123456!"));

        _puntuacionRepositorio.Setup(r => r.ObtenerSaldo(userId)).Returns(100);
        _puntuacionServicio.RegistrarEvento(
            userId,
            origen: "X",
            detalle: "Y",
            puntos: 0,
            estrategiaNombre: "Z");
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void RegistrarEvento_NoPermiteSaldoNegativo()
    {
        var userId = Guid.NewGuid();

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(userId))
            .Returns(new Usuario("Awwwww", "Bwwwwwww", "a@b.com", "Aa123456!"));

        _puntuacionRepositorio.Setup(r => r.ObtenerSaldo(userId)).Returns(10);

        _puntuacionServicio.RegistrarEvento(
            userId,
            origen: "Canje",
            detalle: "FastPass",
            puntos: -20,
            estrategiaNombre: "N/A");
    }

    [TestMethod]
    public void RegistrarEvento_SumaPuntos_ActualizaSaldoYGuardaHistorial()
    {
        var userId = Guid.NewGuid();

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(userId))
            .Returns(new Usuario("Awwwwww", "Bwwwww", "a@b.com", "Aa123456!"));

        _puntuacionRepositorio.Setup(r => r.ObtenerSaldo(userId)).Returns(50);
        _puntuacionRepositorio.Setup(r => r.AgregarMovimiento(It.IsAny<PuntuacionHistorial>()));
        _puntuacionRepositorio.Setup(r => r.ActualizarSaldo(userId, 80));
        _puntuacionRepositorio.Setup(r => r.GuardarCambios());
        _reloj.Setup(r => r.ObtenerAhora()).Returns(new DateTime(2025, 10, 28, 10, 0, 0));

        _puntuacionServicio.RegistrarEvento(
            userId,
            origen: "Visita",
            detalle: "Montaña Rusa",
            puntos: +30,
            estrategiaNombre: "PorAtraccion");

        _usuarioServicio.Verify(s => s.ObtenerUsuarioPorID(userId), Times.Once);
        _puntuacionRepositorio.Verify(r => r.ObtenerSaldo(userId), Times.Once);
        _puntuacionRepositorio.Verify(r => r.AgregarMovimiento(It.IsAny<PuntuacionHistorial>()), Times.Once);
        _puntuacionRepositorio.Verify(r => r.ActualizarSaldo(userId, 80), Times.Once);
        _puntuacionRepositorio.Verify(r => r.GuardarCambios(), Times.Once);
        _usuarioServicio.VerifyNoOtherCalls();
        _puntuacionRepositorio.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void RegistrarEvento_RestaPuntos_ActualizaSaldoCorrectamente()
    {
        var userId = Guid.NewGuid();

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(userId))
            .Returns(new Usuario("Test", "User", "test@mail.com", "Test123!"));

        _puntuacionRepositorio.Setup(r => r.ObtenerSaldo(userId)).Returns(100);
        _puntuacionRepositorio.Setup(r => r.AgregarMovimiento(It.IsAny<PuntuacionHistorial>()));
        _puntuacionRepositorio.Setup(r => r.ActualizarSaldo(userId, 80));
        _puntuacionRepositorio.Setup(r => r.GuardarCambios());
        _reloj.Setup(r => r.ObtenerAhora()).Returns(new DateTime(2025, 11, 7, 10, 0, 0));

        _puntuacionServicio.RegistrarEvento(
            userId,
            origen: "Canje",
            detalle: "Recompensa canjeada",
            puntos: -20,
            estrategiaNombre: "N/A");

        _puntuacionRepositorio.Verify(r => r.ActualizarSaldo(userId, 80), Times.Once);
        _puntuacionRepositorio.Verify(r => r.GuardarCambios(), Times.Once);
    }

    [TestMethod]
    public void RegistrarEvento_ConDetalleNull_UsaStringEmpty()
    {
        var userId = Guid.NewGuid();

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(userId))
            .Returns(new Usuario("Test", "User", "test@mail.com", "Test123!"));

        _puntuacionRepositorio.Setup(r => r.ObtenerSaldo(userId)).Returns(50);

        PuntuacionHistorial? capturado = null;
        _puntuacionRepositorio.Setup(r => r.AgregarMovimiento(It.IsAny<PuntuacionHistorial>()))
            .Callback<PuntuacionHistorial>(p => capturado = p);

        _puntuacionRepositorio.Setup(r => r.ActualizarSaldo(userId, 60));
        _puntuacionRepositorio.Setup(r => r.GuardarCambios());
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        _puntuacionServicio.RegistrarEvento(
            userId,
            origen: "Test",
            detalle: null!,
            puntos: 10,
            estrategiaNombre: "Test");

        Assert.IsNotNull(capturado);
        Assert.AreEqual(string.Empty, capturado.Detalle);
    }

    [TestMethod]
    public void RegistrarEvento_SaldoJustoEnCero_NoLanzaExcepcion()
    {
        var userId = Guid.NewGuid();

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(userId))
            .Returns(new Usuario("Test", "User", "test@mail.com", "Test123!"));

        _puntuacionRepositorio.Setup(r => r.ObtenerSaldo(userId)).Returns(50);
        _puntuacionRepositorio.Setup(r => r.AgregarMovimiento(It.IsAny<PuntuacionHistorial>()));
        _puntuacionRepositorio.Setup(r => r.ActualizarSaldo(userId, 0));
        _puntuacionRepositorio.Setup(r => r.GuardarCambios());
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        _puntuacionServicio.RegistrarEvento(
            userId,
            origen: "Canje",
            detalle: "Todo el saldo",
            puntos: -50,
            estrategiaNombre: "N/A");

        _puntuacionRepositorio.Verify(r => r.ActualizarSaldo(userId, 0), Times.Once);
        _puntuacionRepositorio.Verify(r => r.GuardarCambios(), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CargarEstrategiaPorCombo_JsonVacio_TiraExcepcion()
    {
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "PorCombo",
            IdentificadorEstrategia = "PorCombo",
            ConfiguracionJson = string.Empty
        };

        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        _puntuacionServicio.ObtenerEstrategiaActiva();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CargarEstrategiaPorCombo_JsonNull_TiraExcepcion()
    {
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "PorCombo",
            IdentificadorEstrategia = "PorCombo",
            ConfiguracionJson = null
        };

        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        _puntuacionServicio.ObtenerEstrategiaActiva();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CargarEstrategiaPorCombo_JsonSinPropiedades_TiraExcepcion()
    {
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "PorCombo",
            IdentificadorEstrategia = "PorCombo",
            ConfiguracionJson = "{}"
        };

        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        _puntuacionServicio.ObtenerEstrategiaActiva();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CargarEstrategiaPorCombo_JsonSinPuntosBonificacion_TiraExcepcion()
    {
        var atraccionId = Guid.NewGuid();
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "PorCombo",
            IdentificadorEstrategia = "PorCombo",
            ConfiguracionJson = $@"{{
                ""VentanaMinutos"": 20,
                ""AtraccionesIds"": [""{atraccionId}""]
            }}"
        };

        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        _puntuacionServicio.ObtenerEstrategiaActiva();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CargarEstrategiaPorCombo_ArrayAtraccionesVacio_TiraExcepcion()
    {
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "PorCombo",
            IdentificadorEstrategia = "PorCombo",
            ConfiguracionJson = @"{
                ""PuntosBonificacion"": 100,
                ""VentanaMinutos"": 20,
                ""AtraccionesIds"": []
            }"
        };

        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        _puntuacionServicio.ObtenerEstrategiaActiva();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CargarEstrategiaPorCombo_TodasAtraccionesNoExisten_TiraExcepcion()
    {
        var atraccionId1 = Guid.NewGuid();
        var atraccionId2 = Guid.NewGuid();
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "PorCombo",
            IdentificadorEstrategia = "PorCombo",
            ConfiguracionJson = $@"{{
                ""PuntosBonificacion"": 100,
                ""VentanaMinutos"": 20,
                ""AtraccionesIds"": [""{atraccionId1}"", ""{atraccionId2}""]
            }}"
        };

        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);
        _atraccionServicio.Setup(a => a.ObtenerAtraccion(atraccionId1))
            .Throws(new InvalidOperationException("No existe"));
        _atraccionServicio.Setup(a => a.ObtenerAtraccion(atraccionId2))
            .Throws(new InvalidOperationException("No existe"));

        _puntuacionServicio.ObtenerEstrategiaActiva();
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_TipoDesconocido_RetornaDefault()
    {
        var config = new EstrategiaActivaConfig
        {
            TipoEstrategia = "TipoInexistente",
            IdentificadorEstrategia = "Inexistente"
        };

        _puntuacionRepositorio.Setup(r => r.ObtenerConfigEstrategiaActiva()).Returns(config);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(DateTime.Now);

        var resultado = _puntuacionServicio.ObtenerEstrategiaActiva();

        Assert.IsInstanceOfType(resultado, typeof(PuntuacionPorAtraccion));
    }
}
