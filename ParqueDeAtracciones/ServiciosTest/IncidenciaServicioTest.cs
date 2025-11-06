using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;

namespace ServiciosTest;

[TestClass]
public class IncidenciaServicioTest
{
    private Incidencia _incidencia = null!;
    private Mock<IRepoIncidencia> _incidenciaRepoMock = null!;
    private IncidenciaServicio _incidenciaServicio = null!;

    [TestInitialize]
    public void OnTestInitialize()
    {
        _incidenciaRepoMock = new Mock<IRepoIncidencia>(MockBehavior.Strict);
        _incidenciaServicio = new IncidenciaServicio(_incidenciaRepoMock.Object);
        _incidencia = new Incidencia("Mantenimiento", "Descripción test", 120,
            new DateTime(2025, 11, 5, 10, 0, 0), Guid.NewGuid());
    }

    [TestMethod]
    public void CrearIncidencia_CuandoIncidenciaEsValida_EntoncesRetornaGuidCorrectamente()
    {
        throw new NotImplementedException();
    }
}
