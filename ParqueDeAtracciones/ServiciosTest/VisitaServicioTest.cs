using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;
using Servicios.Interfaces;

namespace ServiciosTest;

[TestClass]
public class VisitaServicioTest
{
    private Mock<IFechaHoraServicio> _fechaMock = null!;
    private Mock<IAtraccionServicio> _servicioAtraccion = null!;
    private Mock<IRepoVisita> _repoMock = null!;
    private Mock<IUsuarioServicio> _usuarioServicio = null!;
    private VisitaServicio _servicio = null!;
    private Mock<IPuntuacionServicio> _puntuacionServicio = null!;

    [TestInitialize]
    public void Setup()
    {
        _repoMock = new Mock<IRepoVisita>(MockBehavior.Strict);
        _fechaMock = new Mock<IFechaHoraServicio>(MockBehavior.Strict);
        _servicioAtraccion = new Mock<IAtraccionServicio>(MockBehavior.Strict);
        _usuarioServicio = new Mock<IUsuarioServicio>(MockBehavior.Strict);
        _puntuacionServicio = new Mock<IPuntuacionServicio>(MockBehavior.Strict);
        _servicio = new VisitaServicio(_repoMock.Object, _fechaMock.Object, _usuarioServicio.Object, _servicioAtraccion.Object,
            _puntuacionServicio.Object);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void CrearVisita_UsuarioNoExiste_TiraKeyNotFound()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        _usuarioServicio.Setup(r => r.ExisteUsuario(usuarioId)).Returns(false);

        _servicio.CrearVisita(usuarioId, atraccionId);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void CrearVisita_AtraccionNoExiste_TiraKeyNotFound()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        _usuarioServicio.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _servicioAtraccion.Setup(r => r.ExisteAtraccion(atraccionId)).Returns(false);

        _servicio.CrearVisita(usuarioId, atraccionId);
    }

    [TestMethod]
    public void ObtenerVisita_Existe_DevuelveEntidad()
    {
        var id = Guid.NewGuid();
        var visita = new Visita();
        _repoMock.Setup(r => r.ObtenerPorId(id)).Returns(visita);

        Visita result = _servicio.ObtenerVisita(id);

        Assert.IsNotNull(result);
        _repoMock.VerifyAll();
    }

    [TestMethod]
    public void ObtenerVisita_NoExiste_TiraKeyNotFound()
    {
        var id = Guid.NewGuid();
        _repoMock.Setup(r => r.ObtenerPorId(id)).Returns((Visita?)null);

        Assert.ThrowsException<KeyNotFoundException>(() => _servicio.ObtenerVisita(id));

        _repoMock.VerifyAll();
    }

    [TestMethod]
    public void ObtenerVisitasPorUsuario_UsuarioExiste_DevuelveListaDelRepo()
    {
        var usuarioId = Guid.NewGuid();
        var lista = new List<Visita> { new(), new() };

        _usuarioServicio.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _repoMock.Setup(r => r.ObtenerPorUsuario(usuarioId)).Returns(lista);

        List<Visita> result = _servicio.ObtenerVisitasPorUsuario(usuarioId);

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);

        _usuarioServicio.VerifyAll();
        _repoMock.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ObtenerVisitasPorUsuario_UsuarioNoExiste_TiraKeyNotFound()
    {
        var usuarioId = Guid.NewGuid();
        _usuarioServicio.Setup(r => r.ExisteUsuario(usuarioId)).Returns(false);

        _servicio.ObtenerVisitasPorUsuario(usuarioId);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CrearVisita_AtraccionConIncidenciasActivas_TiraInvalidOperation()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var atr = new Atraccion();
        atr.AforoActual = 0;
        var usuario = new Usuario();
        _usuarioServicio.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _servicioAtraccion.Setup(r => r.ExisteAtraccion(atraccionId)).Returns(true);
        _usuarioServicio.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(usuario);
        _servicioAtraccion.Setup(r => r.ObtenerAtraccion(atraccionId)).Returns(atr);
        _servicioAtraccion.Setup(s => s.TieneIncidenciasActivas(atraccionId)).Returns(true);
        _puntuacionServicio.Setup(p => p.OtorgarPuntos(atr, usuario)).Returns(100);
        _servicio.CrearVisita(usuarioId, atraccionId);
    }

    [TestMethod]
    public void CrearVisita_AtraccionConIncidenciasPasadas_PermiteCrear()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var ahora = new DateTime(2025, 10, 01, 12, 0, 0, DateTimeKind.Utc);
        var esperado = Guid.NewGuid();
        var usuario = new Usuario();
        var atraccion = new Atraccion { CapacidadMaxima = 10, AforoActual = 0 };
        var puntosEsperados = 100;
        _usuarioServicio.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _servicioAtraccion.Setup(r => r.ExisteAtraccion(atraccionId)).Returns(true);
        _usuarioServicio.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(usuario);
        _servicioAtraccion.Setup(r => r.ObtenerAtraccion(atraccionId)).Returns(atraccion);
        _servicioAtraccion.Setup(s => s.TieneIncidenciasActivas(atraccionId)).Returns(false);
        _fechaMock.Setup(f => f.ObtenerAhora()).Returns(ahora);
        _usuarioServicio.Setup(u => u.TieneTicketValidoParaAtraccion(usuarioId, atraccionId)).Returns(true);
        _repoMock.Setup(r => r.ExisteVisitaActiva(usuarioId, atraccionId)).Returns(false);
        _puntuacionServicio.Setup(p => p.OtorgarPuntos(atraccion, usuario)).Returns(puntosEsperados);
        var estrategia = new Mock<EstrategiaPuntuacion>();
        estrategia.Setup(e => e.Nombre).Returns("PorAtraccion");
        _puntuacionServicio.Setup(p => p.ObtenerEstrategiaActiva()).Returns(estrategia.Object);
        _puntuacionServicio.Setup(p => p.RegistrarEvento(usuarioId, "Visita", It.IsAny<string>(),
            puntosEsperados, "PorAtraccion"));
        _repoMock.Setup(r => r.Crear(It.Is<Visita>(v =>
            v.UsuarioId == usuarioId &&
            v.AtraccionId == atraccionId &&
            v.FechaVisita == ahora &&
            v.Puntuacion == puntosEsperados))).Returns(esperado);
        var ret = _servicio.CrearVisita(usuarioId, atraccionId);
        Assert.AreEqual(esperado, ret);
        _servicioAtraccion.Verify(s => s.TieneIncidenciasActivas(atraccionId), Times.Once);
    }

    [TestMethod]
    public void CrearVisita_AtraccionConIncidenciasFuturas_PermiteCrear()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var ahora = new DateTime(2025, 10, 01, 12, 0, 0, DateTimeKind.Utc);
        var esperado = Guid.NewGuid();
        var usuario = new Usuario();
        var atraccion = new Atraccion { CapacidadMaxima = 10, AforoActual = 0 };
        var puntosEsperados = 100;
        _usuarioServicio.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _servicioAtraccion.Setup(r => r.ExisteAtraccion(atraccionId)).Returns(true);
        _usuarioServicio.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(usuario);
        _servicioAtraccion.Setup(r => r.ObtenerAtraccion(atraccionId)).Returns(atraccion);
        _servicioAtraccion.Setup(s => s.TieneIncidenciasActivas(atraccionId)).Returns(false);
        _fechaMock.Setup(f => f.ObtenerAhora()).Returns(ahora);
        _usuarioServicio.Setup(u => u.TieneTicketValidoParaAtraccion(usuarioId, atraccionId)).Returns(true);
        _repoMock.Setup(r => r.ExisteVisitaActiva(usuarioId, atraccionId)).Returns(false);
        _puntuacionServicio.Setup(p => p.OtorgarPuntos(atraccion, usuario)).Returns(puntosEsperados);
        var estrategia = new Mock<EstrategiaPuntuacion>();
        estrategia.Setup(e => e.Nombre).Returns("PorAtraccion");
        _puntuacionServicio.Setup(p => p.ObtenerEstrategiaActiva()).Returns(estrategia.Object);
        _puntuacionServicio.Setup(p => p.RegistrarEvento(usuarioId, "Visita", It.IsAny<string>(),
            puntosEsperados, "PorAtraccion"));
        _repoMock.Setup(r => r.Crear(It.Is<Visita>(v =>
            v.UsuarioId == usuarioId &&
            v.AtraccionId == atraccionId &&
            v.FechaVisita == ahora &&
            v.Puntuacion == puntosEsperados))).Returns(esperado);
        var ret = _servicio.CrearVisita(usuarioId, atraccionId);
        Assert.AreEqual(esperado, ret);
        _servicioAtraccion.Verify(s => s.TieneIncidenciasActivas(atraccionId), Times.Once);
    }

    [TestMethod]
    public void CrearVisita_AtraccionSinIncidencias_PermiteCrear()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var ahora = new DateTime(2025, 10, 01, 12, 0, 0, DateTimeKind.Utc);
        var esperado = Guid.NewGuid();
        var usuario = new Usuario();
        var atraccion = new Atraccion { CapacidadMaxima = 10, AforoActual = 0 };
        var puntosEsperados = 100;
        _usuarioServicio.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _servicioAtraccion.Setup(r => r.ExisteAtraccion(atraccionId)).Returns(true);
        _usuarioServicio.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(usuario);
        _servicioAtraccion.Setup(r => r.ObtenerAtraccion(atraccionId)).Returns(atraccion);
        _servicioAtraccion.Setup(s => s.TieneIncidenciasActivas(atraccionId)).Returns(false);
        _fechaMock.Setup(f => f.ObtenerAhora()).Returns(ahora);
        _usuarioServicio.Setup(u => u.TieneTicketValidoParaAtraccion(usuarioId, atraccionId)).Returns(true);
        _repoMock.Setup(r => r.ExisteVisitaActiva(usuarioId, atraccionId)).Returns(false);
        _puntuacionServicio.Setup(p => p.OtorgarPuntos(atraccion, usuario)).Returns(puntosEsperados);
        var estrategia = new Mock<EstrategiaPuntuacion>();
        estrategia.Setup(e => e.Nombre).Returns("PorAtraccion");
        _puntuacionServicio.Setup(p => p.ObtenerEstrategiaActiva()).Returns(estrategia.Object);
        _puntuacionServicio.Setup(p => p.RegistrarEvento(usuarioId, "Visita", It.IsAny<string>(),
            puntosEsperados, "PorAtraccion"));
        _repoMock.Setup(r => r.Crear(It.Is<Visita>(v =>
            v.UsuarioId == usuarioId &&
            v.AtraccionId == atraccionId &&
            v.FechaVisita == ahora &&
            v.Puntuacion == puntosEsperados))).Returns(esperado);
        var ret = _servicio.CrearVisita(usuarioId, atraccionId);
        Assert.AreEqual(esperado, ret);
        _servicioAtraccion.Verify(s => s.TieneIncidenciasActivas(atraccionId), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CrearVisita_AforoCompleto_TiraInvalidOperation()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        var atr = new Atraccion();
        atr.AforoActual = atr.CapacidadMaxima;

        var usuario = new Usuario();

        _usuarioServicio.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _servicioAtraccion.Setup(r => r.ExisteAtraccion(atraccionId)).Returns(true);
        _usuarioServicio.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(usuario);
        _servicioAtraccion.Setup(r => r.ObtenerAtraccion(atraccionId)).Returns(atr);
        _servicioAtraccion.Setup(s => s.TieneIncidenciasActivas(atraccionId)).Returns(false);
        _puntuacionServicio.Setup(p => p.OtorgarPuntos(atr, usuario)).Returns(100);
        _servicio.CrearVisita(usuarioId, atraccionId);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CrearVisita_ConRolVisitante_NoCumpleEdadMinima_TiraInvalidOperation()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        var hoy = new DateTime(2025, 10, 01, 12, 00, 00, DateTimeKind.Utc);
        _fechaMock.Setup(f => f.ObtenerAhora()).Returns(hoy);

        var usuario = new Usuario
        {
            Roles = [new RolVisitante { FechaNacimiento = hoy.AddYears(-10).Date }]
        };

        var atr = new Atraccion();
        atr.EdadMinima = 12;

        _usuarioServicio.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _servicioAtraccion.Setup(r => r.ExisteAtraccion(atraccionId)).Returns(true);
        _usuarioServicio.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(usuario);
        _servicioAtraccion.Setup(r => r.ObtenerAtraccion(atraccionId)).Returns(atr);
        _servicioAtraccion.Setup(s => s.TieneIncidenciasActivas(atraccionId)).Returns(false);
        _puntuacionServicio.Setup(p => p.OtorgarPuntos(atr, usuario)).Returns(100);
        _servicio.CrearVisita(usuarioId, atraccionId);
    }

    [TestMethod]
    public void CrearVisita_GuardaLosPuntosGanados_CuandoEstrategiaDevuelvePuntos()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var ahora = new DateTime(2025, 10, 01, 12, 0, 0, DateTimeKind.Utc);
        var esperado = Guid.NewGuid();

        var usuario = new Usuario();
        var atraccion = new Atraccion { CapacidadMaxima = 10, AforoActual = 0 };
        var puntosEsperados = 100;

        _usuarioServicio.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _servicioAtraccion.Setup(r => r.ExisteAtraccion(atraccionId)).Returns(true);
        _usuarioServicio.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(usuario);
        _servicioAtraccion.Setup(r => r.ObtenerAtraccion(atraccionId)).Returns(atraccion);
        _servicioAtraccion.Setup(s => s.TieneIncidenciasActivas(atraccionId)).Returns(false);
        _fechaMock.Setup(f => f.ObtenerAhora()).Returns(ahora);
        _usuarioServicio.Setup(u => u.TieneTicketValidoParaAtraccion(usuarioId, atraccionId)).Returns(true);
        _repoMock.Setup(r => r.ExisteVisitaActiva(usuarioId, atraccionId)).Returns(false);
        _puntuacionServicio.Setup(p => p.OtorgarPuntos(atraccion, usuario)).Returns(puntosEsperados);
        var estrategia = new Mock<EstrategiaPuntuacion>();
        estrategia.SetupGet(e => e.Nombre).Returns("PorAtraccion");
        _puntuacionServicio.Setup(p => p.ObtenerEstrategiaActiva()).Returns(estrategia.Object);
        _puntuacionServicio.Setup(p => p.RegistrarEvento(
            usuarioId,
            "Visita",
            It.IsAny<string>(),
            puntosEsperados,
            "PorAtraccion"));
        _repoMock.Setup(r => r.Crear(It.Is<Visita>(v =>
            v.UsuarioId == usuarioId &&
            v.AtraccionId == atraccionId &&
            v.FechaVisita == ahora &&
            v.Puntuacion == puntosEsperados))).Returns(esperado);

        Guid resultado = _servicio.CrearVisita(usuarioId, atraccionId);

        Assert.AreEqual(esperado, resultado);
        _puntuacionServicio.Verify(p => p.OtorgarPuntos(atraccion, usuario), Times.Once);
        _puntuacionServicio.Verify(p => p.ObtenerEstrategiaActiva(), Times.Once);
        _puntuacionServicio.Verify(p => p.RegistrarEvento(
            usuarioId, "Visita", It.IsAny<string>(), puntosEsperados, "PorAtraccion"), Times.Once);
        _repoMock.VerifyAll();
    }

    [TestMethod]
    public void CrearVisita_ConRolVisitante_SinFechaNacimiento_NoValidaEdadYDevuelveId()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var ahora = new DateTime(2025, 10, 01, 12, 00, 00, DateTimeKind.Utc);
        var esperado = Guid.NewGuid();

        var usuario = new Usuario { Roles = [new RolVisitante { FechaNacimiento = default }] };
        var atr = new Atraccion { CapacidadMaxima = 10, AforoActual = 0 };
        var puntos = 100;

        _usuarioServicio.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _servicioAtraccion.Setup(r => r.ExisteAtraccion(atraccionId)).Returns(true);
        _usuarioServicio.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(usuario);
        _servicioAtraccion.Setup(r => r.ObtenerAtraccion(atraccionId)).Returns(atr);
        _servicioAtraccion.Setup(s => s.TieneIncidenciasActivas(atraccionId)).Returns(false);
        _fechaMock.Setup(f => f.ObtenerAhora()).Returns(ahora);
        _usuarioServicio.Setup(u => u.TieneTicketValidoParaAtraccion(usuarioId, atraccionId)).Returns(true);

        _repoMock.Setup(r => r.ExisteVisitaActiva(usuarioId, atraccionId)).Returns(false);
        _puntuacionServicio.Setup(p => p.OtorgarPuntos(atr, usuario)).Returns(puntos);
        var estrategia = new Mock<EstrategiaPuntuacion>();
        estrategia.SetupGet(e => e.Nombre).Returns("PorAtraccion");
        _puntuacionServicio.Setup(p => p.ObtenerEstrategiaActiva()).Returns(estrategia.Object);
        _puntuacionServicio.Setup(p => p.RegistrarEvento(
            usuarioId,
            "Visita",
            It.IsAny<string>(),
            puntos,
            "PorAtraccion"));
        _repoMock.Setup(r => r.Crear(It.Is<Visita>(v =>
            v.UsuarioId == usuarioId &&
            v.AtraccionId == atraccionId &&
            v.FechaVisita == ahora))).Returns(esperado);

        Guid ret = _servicio.CrearVisita(usuarioId, atraccionId);

        Assert.AreEqual(esperado, ret);
        _usuarioServicio.VerifyAll();
        _servicioAtraccion.VerifyAll();
        _fechaMock.VerifyAll();
        _repoMock.VerifyAll();
        _usuarioServicio.Verify(u => u.TieneTicketValidoParaAtraccion(usuarioId, atraccionId), Times.Once);
    }

    [TestMethod]
    public void CrearVisita_ConRolVisitante_CumpleEdadMinima_CreaYDevuelveId()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        var ahora = new DateTime(2025, 10, 01, 12, 00, 00, DateTimeKind.Utc);
        _fechaMock.Setup(f => f.ObtenerAhora()).Returns(ahora);

        var usuario = new Usuario { Roles = [new RolVisitante { FechaNacimiento = ahora.AddYears(-12).Date }] };

        var atr = new Atraccion { EdadMinima = 12, CapacidadMaxima = 10, AforoActual = 0 };

        var esperado = Guid.NewGuid();
        var puntos = 120;

        _usuarioServicio.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _servicioAtraccion.Setup(r => r.ExisteAtraccion(atraccionId)).Returns(true);
        _usuarioServicio.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(usuario);
        _servicioAtraccion.Setup(r => r.ObtenerAtraccion(atraccionId)).Returns(atr);
        _servicioAtraccion.Setup(s => s.TieneIncidenciasActivas(atraccionId)).Returns(false);
        _usuarioServicio.Setup(u => u.TieneTicketValidoParaAtraccion(usuarioId, atraccionId)).Returns(true);
        _repoMock.Setup(r => r.ExisteVisitaActiva(usuarioId, atraccionId)).Returns(false);
        _puntuacionServicio.Setup(p => p.OtorgarPuntos(atr, usuario)).Returns(puntos);
        var estrategia = new Mock<EstrategiaPuntuacion>();
        estrategia.SetupGet(e => e.Nombre).Returns("PorAtraccion");
        _puntuacionServicio.Setup(p => p.ObtenerEstrategiaActiva()).Returns(estrategia.Object);
        _puntuacionServicio.Setup(p => p.RegistrarEvento(
            usuarioId,
            "Visita",
            It.IsAny<string>(),
            puntos,
            "PorAtraccion"));
        _repoMock.Setup(r => r.Crear(It.Is<Visita>(v =>
            v.UsuarioId == usuarioId &&
            v.AtraccionId == atraccionId &&
            v.FechaVisita == ahora &&
            v.Puntuacion == puntos))).Returns(esperado);

        var ret = _servicio.CrearVisita(usuarioId, atraccionId);

        Assert.AreEqual(esperado, ret);
        _usuarioServicio.VerifyAll();
        _servicioAtraccion.VerifyAll();
        _fechaMock.VerifyAll();
        _repoMock.VerifyAll();
        _usuarioServicio.Verify(u => u.TieneTicketValidoParaAtraccion(usuarioId, atraccionId), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ReporteUsoAtracciones_HastaMenorQueDesde_TiraArgumentException()
    {
        var desde = new DateTime(2025, 02, 01);
        var hasta = new DateTime(2025, 01, 31);

        _servicio.ReporteUsoAtracciones(desde, hasta);
    }

    [TestMethod]
    public void ReporteUsoAtracciones_SinVisitas_DevuelveVacio()
    {
        var desde = new DateTime(2025, 01, 01);
        var hasta = new DateTime(2025, 01, 31);

        _repoMock.Setup(r => r.ObtenerEntre(desde, hasta))
            .Returns([]);

        List<Reporte> result = _servicio.ReporteUsoAtracciones(desde, hasta);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);

        _repoMock.Verify(r => r.ObtenerEntre(desde, hasta), Times.Once);
        _servicioAtraccion.Verify(a => a.ObtenerAtraccion(It.IsAny<Guid>()), Times.Never);
        _repoMock.VerifyNoOtherCalls();
        _servicioAtraccion.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ReporteUsoAtracciones_RangoValido_AgrupaOrdenaYResuelveNombres()
    {
        var desde = new DateTime(2025, 01, 01);
        var hasta = new DateTime(2025, 01, 31);
        var atrA = Guid.NewGuid();
        var atrB = Guid.NewGuid();
        var atrC = Guid.NewGuid();
        var visitas = new List<Visita>
        {
            new() { AtraccionId = atrA },
            new() { AtraccionId = atrA },
            new() { AtraccionId = atrA },
            new() { AtraccionId = atrB },
            new() { AtraccionId = atrB },
            new() { AtraccionId = atrC }
        };
        _repoMock.Setup(r => r.ObtenerEntre(desde, hasta)).Returns(visitas);
        _servicioAtraccion.Setup(a => a.ObtenerAtraccion(atrA))
            .Returns(new Atraccion { Id = atrA, Nombre = "Montaña Rusa" });
        _servicioAtraccion.Setup(a => a.ObtenerAtraccion(atrB)).Returns(new Atraccion { Id = atrB, Nombre = "Noria" });
        _servicioAtraccion.Setup(a => a.ObtenerAtraccion(atrC)).Returns((Atraccion?)null);

        List<Reporte> result = _servicio.ReporteUsoAtracciones(desde, hasta);

        Assert.IsNotNull(result);
        Assert.AreEqual(3, result.Count, "Deben existir 3 ítems (uno por atracción).");
        Assert.AreEqual(atrA, result[0].AtraccionId);
        Assert.AreEqual(3, result[0].CantidadVisitas);
        Assert.AreEqual("Montaña Rusa", result[0].NombreAtraccion);
        Assert.AreEqual(atrB, result[1].AtraccionId);
        Assert.AreEqual(2, result[1].CantidadVisitas);
        Assert.AreEqual("Noria", result[1].NombreAtraccion);
        Assert.AreEqual(atrC, result[2].AtraccionId);
        Assert.AreEqual(1, result[2].CantidadVisitas);
        Assert.AreEqual("(Atracción no disponible)", result[2].NombreAtraccion);
        _repoMock.Verify(r => r.ObtenerEntre(desde, hasta), Times.Once);
        _servicioAtraccion.Verify(a => a.ObtenerAtraccion(atrA), Times.Once);
        _servicioAtraccion.Verify(a => a.ObtenerAtraccion(atrB), Times.Once);
        _servicioAtraccion.Verify(a => a.ObtenerAtraccion(atrC), Times.Once);
        _repoMock.VerifyNoOtherCalls();
        _servicioAtraccion.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ReporteUsoAtracciones_PasaParametrosCorrectosAlRepo()
    {
        var desde = new DateTime(2025, 03, 10, 8, 0, 0, DateTimeKind.Utc);
        var hasta = new DateTime(2025, 03, 20, 18, 30, 0, DateTimeKind.Utc);

        var atr = Guid.NewGuid();
        var visitas = new List<Visita> { new() { AtraccionId = atr } };

        _repoMock.Setup(r => r.ObtenerEntre(desde, hasta)).Returns(visitas);
        _servicioAtraccion.Setup(a => a.ObtenerAtraccion(atr)).Returns(new Atraccion { Id = atr, Nombre = "Barco Pirata" });

        List<Reporte> result = _servicio.ReporteUsoAtracciones(desde, hasta);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(atr, result[0].AtraccionId);
        Assert.AreEqual("Barco Pirata", result[0].NombreAtraccion);
        Assert.AreEqual(1, result[0].CantidadVisitas);
        _repoMock.Verify(r => r.ObtenerEntre(desde, hasta), Times.Once);
        _servicioAtraccion.Verify(a => a.ObtenerAtraccion(atr), Times.Once);
        _repoMock.VerifyNoOtherCalls();
        _servicioAtraccion.VerifyNoOtherCalls();
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void MarcarSalida_VisitaNoExiste_TiraKeyNotFound()
    {
        var visitaId = Guid.NewGuid();
        _repoMock.Setup(r => r.ObtenerPorId(visitaId)).Returns((Visita?)null);
        _servicio.MarcarSalida(visitaId);
    }

    [TestMethod]
    public void MarcarSalida_VisitaExiste_DisminuyeAforoEnUno_NoBajaDeCero()
    {
        var visitaId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        var visita = new Visita { Id = visitaId, AtraccionId = atraccionId };
        var atr = new Atraccion { Id = atraccionId, AforoActual = 5 };

        _repoMock.Setup(r => r.ObtenerPorId(visitaId)).Returns(visita);
        _repoMock.Setup(r => r.Actualizar(visita));
        _servicioAtraccion.Setup(a => a.ObtenerAtraccion(atraccionId)).Returns(atr);
        _servicioAtraccion.Setup(a => a.ModificarAtraccion(atraccionId, atr));
        _servicio.MarcarSalida(visitaId);
        Assert.AreEqual(4, atr.AforoActual);

        _repoMock.Verify(r => r.ObtenerPorId(visitaId), Times.Once);
        _repoMock.Verify(r => r.Actualizar(visita), Times.Once);
        _servicioAtraccion.Verify(a => a.ObtenerAtraccion(atraccionId), Times.Once);
        _servicioAtraccion.Verify(a => a.ModificarAtraccion(atraccionId, atr), Times.Once);
        _repoMock.VerifyNoOtherCalls();
        _servicioAtraccion.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void MarcarSalida_AforoYaEsCero_PermaneceEnCero()
    {
        var visitaId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        var visita = new Visita { Id = visitaId, AtraccionId = atraccionId };
        var atr = new Atraccion { Id = atraccionId, AforoActual = 0 };

        _repoMock.Setup(r => r.ObtenerPorId(visitaId)).Returns(visita);
        _repoMock.Setup(r => r.Actualizar(visita));
        _servicioAtraccion.Setup(a => a.ObtenerAtraccion(atraccionId)).Returns(atr);
        _servicioAtraccion.Setup(a => a.ModificarAtraccion(atraccionId, atr));
        _servicio.MarcarSalida(visitaId);
        Assert.AreEqual(0, atr.AforoActual);

        _repoMock.Verify(r => r.ObtenerPorId(visitaId), Times.Once);
        _repoMock.Verify(r => r.Actualizar(visita), Times.Once);
        _servicioAtraccion.Verify(a => a.ObtenerAtraccion(atraccionId), Times.Once);
        _servicioAtraccion.Verify(a => a.ModificarAtraccion(atraccionId, atr), Times.Once);
        _repoMock.VerifyNoOtherCalls();
        _servicioAtraccion.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void MarcarSalida_LlamaActualizarYResuelveAtraccionPorId()
    {
        var visitaId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        var visita = new Visita { Id = visitaId, AtraccionId = atraccionId };
        var atr = new Atraccion { Id = atraccionId, AforoActual = 2 };

        _repoMock.Setup(r => r.ObtenerPorId(visitaId)).Returns(visita);
        _repoMock.Setup(r => r.Actualizar(visita));
        _servicioAtraccion.Setup(a => a.ObtenerAtraccion(atraccionId)).Returns(atr);
        _servicioAtraccion.Setup(a => a.ModificarAtraccion(atraccionId, atr));
        _servicio.MarcarSalida(visitaId);

        _repoMock.Verify(r => r.ObtenerPorId(visitaId), Times.Once);
        _repoMock.Verify(r => r.Actualizar(visita), Times.Once);
        _servicioAtraccion.Verify(a => a.ObtenerAtraccion(atraccionId), Times.Once);
        _servicioAtraccion.Verify(a => a.ModificarAtraccion(atraccionId, atr), Times.Once);
    }
}
