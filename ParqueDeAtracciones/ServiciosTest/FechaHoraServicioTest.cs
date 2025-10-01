using DataAccess.Repositorios.Interfaces;
using Moq;
using Servicios;

namespace ServiciosTest;

[TestClass]
public class FechaHoraServicioTest
{
    private static Mock<IRepoFechaHora> _repo = null!;
    private DateTime _fechaHoraDePrueba;
    private FechaHoraServicio _servicio = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _repo = new Mock<IRepoFechaHora>(MockBehavior.Strict);
        _fechaHoraDePrueba = new DateTime(2025, 9, 24, 18, 00, 00);
        _servicio = new FechaHoraServicio(_repo.Object, () => _fechaHoraDePrueba);
    }

    [TestMethod]
    public void ObtenerAhora_SinConfiguracion_UsaFechaHoraDePrueba()
    {
        _repo.Setup(r => r.ObtenerFechaHoraConfigurada()).Returns((DateTime?)null);

        DateTime ahora = _servicio.ObtenerAhora();

        Assert.AreEqual(_fechaHoraDePrueba, ahora);
        _repo.Verify(r => r.ObtenerFechaHoraConfigurada(), Times.Once);
        _repo.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ObtenerAhora_ConConfiguracion_RetornaConfigurada()
    {
        var configurada = new DateTime(2025, 9, 2, 14, 45, 00);
        _repo.Setup(r => r.ObtenerFechaHoraConfigurada()).Returns(configurada);

        DateTime ahora = _servicio.ObtenerAhora();

        Assert.AreEqual(configurada, ahora);
        _repo.Verify(r => r.ObtenerFechaHoraConfigurada(), Times.Once);
        _repo.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void EsConfigurada_CuandoHayValor_RetornaTrue()
    {
        _repo.Setup(r => r.ObtenerFechaHoraConfigurada()).Returns(new DateTime(2025, 9, 2, 14, 45, 00));

        var esConfigurada = _servicio.LaHoraEsConfigurada();

        Assert.IsTrue(esConfigurada);
        _repo.Verify(r => r.ObtenerFechaHoraConfigurada(), Times.Once);
        _repo.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void EsConfigurada_CuandoNoHayValor_RetornaFalse()
    {
        _repo.Setup(r => r.ObtenerFechaHoraConfigurada()).Returns((DateTime?)null);

        var esConfigurada = _servicio.LaHoraEsConfigurada();

        Assert.IsFalse(esConfigurada);
        _repo.Verify(r => r.ObtenerFechaHoraConfigurada(), Times.Once);
        _repo.VerifyNoOtherCalls();
    }

    [TestMethod]
    public void ConfigurarFechaHora_Valida_LlamaRepositorioConFechaParseada()
    {
        var esperado = new DateTime(2025, 9, 2, 14, 45, 00);
        _repo.Setup(r => r.EstablecerConfigurada(esperado));

        _servicio.ConfigurarFechaHora("2025-09-02T14:45");

        _repo.Verify(r => r.EstablecerConfigurada(esperado), Times.Once);
        _repo.VerifyNoOtherCalls();
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ConfigurarFechaHora_NullOVacio_TiraArgumentException()
    {
        _servicio.ConfigurarFechaHora(null!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ConfigurarFechaHora_SinCumplirElFormato_TiraArgumentException()
    {
        _servicio.ConfigurarFechaHora("02/09/2025 14:45");
    }
}
