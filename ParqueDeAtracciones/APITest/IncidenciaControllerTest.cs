using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;

[TestClass]
public class IncidenciaControllerTest
{
    private Incidencia _incidencia = null!;
    private IncidenciaController _incidenciaController = null!;
    private IncidenciaRequest _incidenciaRequest = null!;
    private Mock<IIncidenciaServicio> _incidenciaServicioMock = null!;
    private DateTime horario = new DateTime(2025, 11, 10, 8, 0, 0);

    [TestInitialize]
    public void OnTestInitialize()
    {
        _incidenciaServicioMock = new Mock<IIncidenciaServicio>(MockBehavior.Strict);
        _incidenciaController = new IncidenciaController(_incidenciaServicioMock.Object);
        _incidenciaRequest = new IncidenciaRequest("Mantenimiento preventivo", "Revisión mensual de sistemas", 120,
            horario, Guid.NewGuid());
        _incidencia = new Incidencia("Test", "Descripción test", 60, new DateTime(2025, 11, 5, 10, 0, 0),
            Guid.NewGuid());
    }

    [TestMethod]
    public void CrearIncidencia_CuandoSeInvoca_EntoncesRetornaCreated()
    {
        throw new NotImplementedException();
    }
}
