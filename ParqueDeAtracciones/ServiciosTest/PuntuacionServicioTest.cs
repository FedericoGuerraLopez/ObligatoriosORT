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
        _puntuacionServicio = new PuntuacionServicio();
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_CuandoEstrategiaEsRolTiraExcepcion()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _puntuacionServicio.CambiarEstrategiaActiva(null!));
        _puntuacionRepositorio.Verify(r => r.CambiarEstrategiaActiva(null!), Times.Never);
    }
}
