using DataAccess.Repositorios.Interfaces;
using Dominio;
using Modelos.Request;
using Modelos.Response;
using Moq;
using Servicios;

namespace ServiciosTest;

[TestClass]
public class AtraccionServicioTest
{
    private static Mock<IRepoAtraccion> _atraccionRepositorio = null;
    private AtraccionServicio _atraccionServicio = null;
    private Atraccion _atraccion = null;
    private AtraccionResponse _atraccionResponse = null;
    private AtraccionRequest _atraccionRequest = null;

    [TestInitialize]
    public void OnInitialized()
    {
        _atraccionRepositorio = new Mock<IRepoAtraccion>(MockBehavior.Strict);
        _atraccionServicio = new AtraccionServicio(_atraccionRepositorio.Object);
        _atraccion = new Atraccion();
        _atraccionResponse = new AtraccionResponse()
        {
            Nombre = "Subi baja supremo",
            Tipo = "subi baja",
            Descripcion = "supermo",
            CapacidadMaxima = 2,
            EdadMinima = 100,
            FechaCreado = DateTime.Today,
            AforoActual = 0,
        };
        _atraccionRequest = new AtraccionRequest()
        {
            Nombre = "Subi baja supremo",
            Tipo = "subi baja",
            Descripcion = "supermo",
            CapacidadMaxima = 2,
            EdadMinima = 100,
            AforoActual = 0
        };
    }

    [TestMethod]
    public void AgregarAtraccion_devuelve_id_y_persistE_con_campos_mappeados()
    {
        // Arrange
        var req = new AtraccionRequest
        {
            Nombre = "Subi baja supremo",
            Tipo = "subi baja",
            Descripcion = "supermo",
            CapacidadMaxima = 2,
            EdadMinima = 100,
            AforoActual = 0
        };

        var expectedId = Guid.NewGuid();

        // Act
        var id = _atraccionServicio.AgregarAtraccion(req);

        // Assert
        Assert.AreEqual(expectedId, id);
        _atraccionRepositorio.Verify(r => r.AgregarAtraccion(It.IsAny<Atraccion>()), Times.Once);
        _atraccionRepositorio.VerifyNoOtherCalls();
    }
}
