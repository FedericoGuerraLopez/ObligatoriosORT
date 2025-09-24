using DataAccess.Repositorios.Interfaces;
using Moq;
using Servicios;

namespace ServiciosTest;
[TestClass]
public class FechaHoraServicioTest
{
    private static Mock<IRepoFechaHora> _repo = null!;
    private FechaHoraServicio _servicio = null!;
    private DateTime _fechaHoraDePrueba;

    [TestInitialize]
    public void OnInitialized()
    {
        _repo = new Mock<IRepoFechaHora>(MockBehavior.Strict);
        _fechaHoraDePrueba = new DateTime(2025, 9, 24, 18, 00, 00);

        // Inyectamos la “hora actual” simulada para que los tests sean deterministas
        _servicio = new FechaHoraServicio(_repo.Object, () => _fechaHoraDePrueba);
    }

    [TestMethod]
    public void ObtenerAhora_SinConfiguracion_UsaFechaHoraDePrueba()
    {
        _repo.Setup(r => r.ObtenerFechaHoraConfigurada()).Returns((DateTime?)null);

        var ahora = _servicio.ObtenerAhora();

        Assert.AreEqual(_fechaHoraDePrueba, ahora);
        _repo.Verify(r => r.ObtenerFechaHoraConfigurada(), Times.Once);
        _repo.VerifyNoOtherCalls();
    }
}
