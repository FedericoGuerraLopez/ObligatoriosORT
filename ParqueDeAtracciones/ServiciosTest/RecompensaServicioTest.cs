using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;
using Servicios.Interfaces;

namespace ServiciosTest;

[TestClass]
public class RecompensaServicioTest
{
    private static Mock<IRepoRecompensa> _recompensaRepo = null!;
    private static Mock<IRepoCanje> _canjeRepo = null!;
    private static Mock<IUsuarioServicio> _usuarioServicio = null!;
    private static Mock<IPuntuacionServicio> _puntosSrv = null!;
    private static Mock<IFechaHoraServicio> _reloj = null!;

    private RecompensaServicio _svc = null!;
    private Recompensa _recompensa = null!;
    private Usuario _usuario = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _recompensaRepo = new Mock<IRepoRecompensa>(MockBehavior.Strict);
        _canjeRepo = new Mock<IRepoCanje>(MockBehavior.Strict);
        _usuarioServicio = new Mock<IUsuarioServicio>(MockBehavior.Strict);
        _puntosSrv = new Mock<IPuntuacionServicio>(MockBehavior.Strict);
        _reloj = new Mock<IFechaHoraServicio>(MockBehavior.Strict);

        _svc = new RecompensaServicio(
            _recompensaRepo.Object,
            _canjeRepo.Object,
            _usuarioServicio.Object,
            _puntosSrv.Object,
            _reloj.Object);

        _recompensa = new Recompensa
        {
            Id = Guid.NewGuid(),
            Nombre = "FastPass",
            Descripcion = "Fila rápida",
            CostoPuntos = 100,
            CantidadDisponible = 3,
            NivelMembresiaRequerido = "VIP"
        };

        _usuario = new Usuario("Ana", "Pérez", "ana@parque.com", "Ana1234!");
        _usuario.AgregarRol(new RolVisitante(new DateTime(2000, 1, 1), "VIP"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CrearRecompensa_CuandoEsNull_TiraArgumentNullException()
    {
        _svc.CrearRecompensa(null!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CrearRecompensa_CuandoNombreVacio_TiraArgumentException()
    {
        var r = new Recompensa { Nombre = string.Empty, CostoPuntos = 10, CantidadDisponible = 1, Descripcion = "x" };
        _svc.CrearRecompensa(r);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CrearRecompensa_CuandoNombreEnUso_TiraArgumentException()
    {
        _recompensaRepo.Setup(r => r.NombreEnUso(_recompensa.Nombre)).Returns(true);
        _svc.CrearRecompensa(_recompensa);
    }

    [TestMethod]
    public void CrearRecompensa_LlamaAlRepositorioCorrectamente_EntoncesRetornaId()
    {
        var expectedId = Guid.NewGuid();
        _recompensaRepo.Setup(r => r.NombreEnUso(_recompensa.Nombre)).Returns(false);
        _recompensaRepo.Setup(r => r.AgregarRecompensa(_recompensa)).Returns(expectedId);

        Guid id = _svc.CrearRecompensa(_recompensa);

        Assert.AreEqual(expectedId, id);
        _recompensaRepo.Verify(r => r.AgregarRecompensa(It.IsAny<Recompensa>()), Times.Once);
        _recompensaRepo.Verify(r => r.NombreEnUso(_recompensa.Nombre), Times.Once);
        _recompensaRepo.VerifyNoOtherCalls();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CanjearRecompensa_UsuarioInexistente_TiraInvalidOperation()
    {
        var usuarioId = Guid.NewGuid();
        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(usuarioId))
            .Throws(new InvalidOperationException("El usuario con ID no existe"));

        _svc.CanjearRecompensa(usuarioId, _recompensa.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void CanjearRecompensa_RecompensaInexistente_TiraKeyNotFound()
    {
        var usuarioId = Guid.NewGuid();
        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(usuarioId)).Returns(_usuario);
        _recompensaRepo.Setup(r => r.ObtenerRecompensa(_recompensa.Id)).Returns((Recompensa?)null);

        _svc.CanjearRecompensa(usuarioId, _recompensa.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CanjearRecompensa_SinStock_TiraInvalidOperation()
    {
        var usuarioId = Guid.NewGuid();
        _recompensa.CantidadDisponible = 0;

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(usuarioId)).Returns(_usuario);
        _recompensaRepo.Setup(r => r.ObtenerRecompensa(_recompensa.Id)).Returns(_recompensa);

        _svc.CanjearRecompensa(usuarioId, _recompensa.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CanjearRecompensa_SinSaldo_TiraInvalidOperation()
    {
        var usuarioId = Guid.NewGuid();

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(usuarioId)).Returns(_usuario);
        _recompensaRepo.Setup(r => r.ObtenerRecompensa(_recompensa.Id)).Returns(_recompensa);
        _puntosSrv.Setup(p => p.ObtenerSaldo(usuarioId)).Returns(50);

        _svc.CanjearRecompensa(usuarioId, _recompensa.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CanjearRecompensa_CostoInvalido_TiraInvalidOperation()
    {
        var usuarioId = Guid.NewGuid();
        _recompensa.CostoPuntos = 0;

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(usuarioId)).Returns(_usuario);
        _recompensaRepo.Setup(r => r.ObtenerRecompensa(_recompensa.Id)).Returns(_recompensa);

        _svc.CanjearRecompensa(usuarioId, _recompensa.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CanjearRecompensa_NivelInsuficiente_TiraInvalidOperation()
    {
        var usuarioId = Guid.NewGuid();
        _recompensa.NivelMembresiaRequerido = "Premium"; // usuario es Estandar

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(usuarioId)).Returns(_usuario);
        _recompensaRepo.Setup(r => r.ObtenerRecompensa(_recompensa.Id)).Returns(_recompensa);

        _svc.CanjearRecompensa(usuarioId, _recompensa.Id);
    }

    [TestMethod]
    public void CanjearRecompensa_PersisteCanje_ActualizaStock_YRegistraEvento()
    {
        var usuarioId = Guid.NewGuid();
        var recompensaId = _recompensa.Id;
        var ahora = new DateTime(2025, 10, 28, 12, 0, 0);

        _usuarioServicio.Setup(s => s.ObtenerUsuarioPorID(usuarioId)).Returns(_usuario);
        _recompensaRepo.Setup(r => r.ObtenerRecompensa(recompensaId)).Returns(_recompensa);
        _puntosSrv.Setup(p => p.ObtenerSaldo(usuarioId)).Returns(150);
        _reloj.Setup(r => r.ObtenerAhora()).Returns(ahora);

        _canjeRepo.Setup(c => c.AgregarCanje(It.Is<Canje>(x =>
            x.UsuarioId == usuarioId &&
            x.RecompensaId == recompensaId &&
            x.PuntosDebitados == _recompensa.CostoPuntos &&
            x.Fecha == ahora)));

        _recompensaRepo.Setup(r =>
            r.ModificarRecompensa(recompensaId, It.Is<Recompensa>(x => x.CantidadDisponible == 2)));
        _recompensaRepo.Setup(r => r.GuardarCambios());

        _puntosSrv.Setup(p => p.RegistrarEvento(
            usuarioId,
            "Canje",
            _recompensa.Nombre,
            -_recompensa.CostoPuntos,
            "N/A"));

        Guid canjeId = _svc.CanjearRecompensa(usuarioId, recompensaId);

        Assert.AreNotEqual(Guid.Empty, canjeId);

        _usuarioServicio.Verify(s => s.ObtenerUsuarioPorID(usuarioId), Times.Once);
        _recompensaRepo.Verify(r => r.ObtenerRecompensa(recompensaId), Times.Once);
        _puntosSrv.Verify(p => p.ObtenerSaldo(usuarioId), Times.Once);
        _reloj.Verify(r => r.ObtenerAhora(), Times.Once);
        _canjeRepo.Verify(c => c.AgregarCanje(It.IsAny<Canje>()), Times.Once);
        _recompensaRepo.Verify(r => r.ModificarRecompensa(recompensaId, It.IsAny<Recompensa>()), Times.Once);
        _recompensaRepo.Verify(r => r.GuardarCambios(), Times.Once);
        _puntosSrv.Verify(
            p => p.RegistrarEvento(usuarioId, "Canje", _recompensa.Nombre, -_recompensa.CostoPuntos, "N/A"),
            Times.Once);

        _usuarioServicio.VerifyNoOtherCalls();
        _recompensaRepo.VerifyNoOtherCalls();
        _canjeRepo.VerifyNoOtherCalls();
        _puntosSrv.VerifyNoOtherCalls();
        _reloj.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ObtenerRecompensas_SinDatos_RetornaListaVacia()
    {
        // Arrange
        _recompensaRepo.Setup(r => r.ObtenerRecompensas()).Returns(new List<Recompensa>());

        // Act
        var lista = _svc.ObtenerRecompensas();

        // Assert
        Assert.IsNotNull(lista);
        Assert.AreEqual(0, lista.Count);

        _recompensaRepo.Verify(r => r.ObtenerRecompensas(), Times.Once);
        _recompensaRepo.VerifyNoOtherCalls();
        _canjeRepo.VerifyNoOtherCalls();
        _usuarioServicio.VerifyNoOtherCalls();
        _puntosSrv.VerifyNoOtherCalls();
        _reloj.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ObtenerRecompensas_ConDatos_RetornaListaDelRepo()
    {
        // Arrange
        var r1 = new Recompensa
        {
            Id = Guid.NewGuid(),
            Nombre = "FastPass",
            Descripcion = "Acceso prioritario",
            CostoPuntos = 100,
            CantidadDisponible = 10,
            NivelMembresiaRequerido = "VIP"
        };
        var r2 = new Recompensa
        {
            Id = Guid.NewGuid(),
            Nombre = "Combo Snacks",
            Descripcion = "Pop + Nachos",
            CostoPuntos = 80,
            CantidadDisponible = 5,
            NivelMembresiaRequerido = null
        };

        _recompensaRepo.Setup(r => r.ObtenerRecompensas()).Returns(new List<Recompensa> { r1, r2 });

        // Act
        var lista = _svc.ObtenerRecompensas();

        // Assert
        Assert.IsNotNull(lista);
        Assert.AreEqual(2, lista.Count);
        CollectionAssert.AreEquivalent(
            new[] { "FastPass", "Combo Snacks" },
            lista.Select(x => x.Nombre).ToArray()
        );

        _recompensaRepo.Verify(r => r.ObtenerRecompensas(), Times.Once);
        _recompensaRepo.VerifyNoOtherCalls();
        _canjeRepo.VerifyNoOtherCalls();
        _usuarioServicio.VerifyNoOtherCalls();
        _puntosSrv.VerifyNoOtherCalls();
        _reloj.VerifyNoOtherCalls();
    }
}
