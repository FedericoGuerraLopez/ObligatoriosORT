using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;
using Servicios.Interfaces;

namespace ServiciosTest;
[TestClass]
public class VisitaServicioTest
{
    private Mock<IRepoVisita> _repoMock = null!;
    private Mock<IFechaHoraServicio> _fechaMock = null!;
    private VisitaServicio _servicio = null!;
    private Mock<IRepoAtraccion> _repoAtraccion = null!;
    private Mock<IRepoUsuario> _repoUsuario = null!;

    [TestInitialize]
    public void Setup()
    {
        _repoMock = new Mock<IRepoVisita>(MockBehavior.Strict);
        _fechaMock = new Mock<IFechaHoraServicio>(MockBehavior.Strict);
        _repoUsuario = new Mock<IRepoUsuario>(MockBehavior.Strict);
        _repoAtraccion = new Mock<IRepoAtraccion>(MockBehavior.Strict);
         _servicio = new VisitaServicio(_repoMock.Object, _fechaMock.Object,_repoUsuario.Object, _repoAtraccion.Object);
    }

    [TestMethod]
    public void CrearVisita_LlamaRepoConFechaDeReloj_YDevuelveId()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var ahora = new DateTime(2025, 09, 02, 14, 45, 00, DateTimeKind.Utc);
        var esperado = Guid.NewGuid();

        // NEW: existen usuario y atracción
        _repoUsuario.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _repoAtraccion.Setup(r => r.ExisteAtraccion(atraccionId)).Returns(true);

        // hora “en uso”
        _fechaMock.Setup(f => f.ObtenerAhora()).Returns(ahora);

        // repo guarda con la fecha provista
        _repoMock.Setup(r => r.Crear(It.Is<Visita>(v =>
            v.UsuarioId == usuarioId &&
            v.AtraccionId == atraccionId &&
            v.FechaVisita == ahora
        ))).Returns(esperado);

        var ret = _servicio.CrearVisita(usuarioId, atraccionId);

        Assert.AreEqual(esperado, ret);

        _repoUsuario.VerifyAll();
        _repoAtraccion.VerifyAll();
        _fechaMock.VerifyAll();
        _repoMock.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void CrearVisita_UsuarioNoExiste_TiraKeyNotFound()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        _repoUsuario.Setup(r => r.ExisteUsuario(usuarioId)).Returns(false);

        _servicio.CrearVisita(usuarioId, atraccionId);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void CrearVisita_AtraccionNoExiste_TiraKeyNotFound()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        _repoUsuario.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _repoAtraccion.Setup(r => r.ExisteAtraccion(atraccionId)).Returns(false);

        _servicio.CrearVisita(usuarioId, atraccionId);
    }

    [TestMethod]
    public void ObtenerVisita_Existe_DevuelveEntidad()
    {
        var id = Guid.NewGuid();
        var visita = new Visita();

        _repoMock.Setup(r => r.ObtenerPorId(id)).Returns(visita);

        var result = _servicio.ObtenerVisita(id);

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
        var lista = new List<Visita> { new Visita(), new Visita() };

        _repoUsuario.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _repoMock.Setup(r => r.ObtenerPorUsuario(usuarioId)).Returns(lista);

        var result = _servicio.ObtenerVisitasPorUsuario(usuarioId);

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);

        _repoUsuario.VerifyAll();
        _repoMock.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void ObtenerVisitasPorUsuario_UsuarioNoExiste_TiraKeyNotFound()
    {
        var usuarioId = Guid.NewGuid();
        _repoUsuario.Setup(r => r.ExisteUsuario(usuarioId)).Returns(false);

        _servicio.ObtenerVisitasPorUsuario(usuarioId);
    }
}
