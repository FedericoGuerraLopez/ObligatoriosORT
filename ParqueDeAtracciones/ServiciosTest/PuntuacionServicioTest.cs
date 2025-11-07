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
        _puntuacionServicio =
            new PuntuacionServicio(_puntuacionRepositorio.Object, _usuarioServicio.Object, _reloj.Object);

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
        _puntuacionRepositorio.Verify(r => r.CambiarEstrategiaActiva(null!), Times.Never);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_Valida_LlamaRepo()
    {
        EstrategiaPuntuacion estr = new Mock<EstrategiaPuntuacion>().Object;

        _puntuacionRepositorio.Setup(r => r.CambiarEstrategiaActiva(estr));

        _puntuacionServicio.CambiarEstrategiaActiva(estr);

        _puntuacionRepositorio.Verify(r => r.CambiarEstrategiaActiva(estr), Times.Once);
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_CuandoHay_SetEnRepo_RetornaEstrategia()
    {
        var estr = new Mock<EstrategiaPuntuacion>();
        estr.SetupGet(e => e.Nombre).Returns("PorEvento");

        _puntuacionRepositorio.Setup(r => r.ObtenerEstrategiaActiva()).Returns(estr.Object);

        EstrategiaPuntuacion resultado = _puntuacionServicio.ObtenerEstrategiaActiva();

        Assert.AreEqual("PorEvento", resultado.Nombre);
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_CuandoNoExiste_TiraInvalidOperation()
    {
        _puntuacionRepositorio.Setup(r => r.ObtenerEstrategiaActiva())
            .Returns((EstrategiaPuntuacion)null!);

        Assert.ThrowsException<InvalidOperationException>(_puntuacionServicio.ObtenerEstrategiaActiva);
    }

    [TestMethod]
    public void OtorgarPuntos_UsaEstrategiaActivaYRetornaValor()
    {
        var estrategiaMock = new Mock<EstrategiaPuntuacion>();
        estrategiaMock
            .Setup(e => e.CalcularPuntuacion(_atraccion!, _usuario))
            .Returns(150);

        _puntuacionRepositorio
            .Setup(r => r.ObtenerEstrategiaActiva())
            .Returns(estrategiaMock.Object);

        var puntos = _puntuacionServicio.OtorgarPuntos(_atraccion!, _usuario);

        Assert.AreEqual(150, puntos);
        estrategiaMock.Verify(e => e.CalcularPuntuacion(_atraccion!, _usuario), Times.Once);
    }

    [TestMethod]
    public void OtorgarPuntos_SinEstrategiaActiva_TiraInvalidOperation()
    {
        _puntuacionRepositorio
            .Setup(r => r.ObtenerEstrategiaActiva())
            .Returns((EstrategiaPuntuacion?)null);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _puntuacionServicio.OtorgarPuntos(_atraccion!, _usuario));
    }

    [TestMethod]
    public void OtorgarPuntos_DevuelveDiferentesValoresSegunEstrategia()
    {
        var estr1 = new Mock<EstrategiaPuntuacion>();
        estr1.Setup(e => e.CalcularPuntuacion(_atraccion!, _usuario)).Returns(50);

        var estr2 = new Mock<EstrategiaPuntuacion>();
        estr2.Setup(e => e.CalcularPuntuacion(_atraccion!, _usuario)).Returns(200);

        _puntuacionRepositorio.Setup(r => r.ObtenerEstrategiaActiva()).Returns(estr1.Object);
        Assert.AreEqual(50, _puntuacionServicio.OtorgarPuntos(_atraccion!, _usuario));

        _puntuacionRepositorio.Setup(r => r.ObtenerEstrategiaActiva()).Returns(estr2.Object);
        Assert.AreEqual(200, _puntuacionServicio.OtorgarPuntos(_atraccion!, _usuario));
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

        // act -> debe lanzar porque 10 + (-20) < 0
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
        _puntuacionRepositorio.Setup(r => r.ActualizarSaldo(userId, 80)); // 50 + 30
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
        _puntuacionRepositorio.Setup(r => r.ActualizarSaldo(userId, 80)); // 100 - 20 = 80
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
    [ExpectedException(typeof(ArgumentNullException))]
    public void RegistrarEvento_ConOrigenNull_UsaStringEmpty()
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
            origen: null,
            detalle: "Test",
            puntos: 10,
            estrategiaNombre: "Test");

        Assert.IsNotNull(capturado);
        Assert.AreEqual(string.Empty, capturado.Origen);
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
            detalle: null,
            puntos: 10,
            estrategiaNombre: "Test");

        Assert.IsNotNull(capturado);
        Assert.AreEqual(string.Empty, capturado.Detalle);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void RegistrarEvento_ConEstrategiaNombreNull_UsaStringEmpty()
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
            detalle: "Test",
            puntos: 10,
            estrategiaNombre: null);

        Assert.IsNotNull(capturado);
        Assert.AreEqual(string.Empty, capturado.EstrategiaNombre);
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
}
