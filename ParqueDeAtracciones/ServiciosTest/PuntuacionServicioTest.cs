using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;

namespace ServiciosTest;

[TestClass]
public class PuntuacionServicioTest
{
    private static Mock<IRepoPuntuacion> _puntuacionRepositorio = null!;
    private PuntuacionServicio _puntuacionServicio = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _puntuacionRepositorio = new Mock<IRepoPuntuacion>(MockBehavior.Strict);
        _puntuacionServicio = new PuntuacionServicio(_puntuacionRepositorio.Object);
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
        var estr = new Mock<IEstrategiaPuntuacion>().Object;

        _puntuacionRepositorio.Setup(r => r.CambiarEstrategiaActiva(estr));

        _puntuacionServicio.CambiarEstrategiaActiva(estr);

        _puntuacionRepositorio.Verify(r => r.CambiarEstrategiaActiva(estr), Times.Once);
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_CuandoHay_SetEnRepo_RetornaEstrategia()
    {
        var estr = new Mock<IEstrategiaPuntuacion>();
        estr.SetupGet(e => e.Nombre).Returns("PorEvento");

        _puntuacionRepositorio.Setup(r => r.ObtenerEstrategiaActiva()).Returns(estr.Object);

        var resultado = _puntuacionServicio.ObtenerEstrategiaActiva();

        Assert.AreEqual("PorEvento", resultado.Nombre);
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_CuandoNoExiste_TiraInvalidOperation()
    {
        _puntuacionRepositorio.SetupGet(r => r.ObtenerEstrategiaActiva())
            .Returns((IEstrategiaPuntuacion)(null!));

        Assert.ThrowsException<InvalidOperationException>(() => _puntuacionServicio.ObtenerEstrategiaActiva());
    }
}
