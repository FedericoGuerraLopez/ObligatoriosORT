using Dominio;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;

[TestClass]
public class ReporteControllerTest
{
    private ReporteController _controller = null!;
    private Mock<IVisitaServicio> _visitaServicioMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _visitaServicioMock = new Mock<IVisitaServicio>(MockBehavior.Strict);
        _controller = new ReporteController(_visitaServicioMock.Object);
    }

    [TestMethod]
    public void GetUsoAtracciones_ValidRange_ReturnsOkWithData()
    {
        var desde = new DateTime(2025, 01, 01);
        var hasta = new DateTime(2025, 01, 31);
        var atraccion1Id = Guid.NewGuid();
        var atraccion2Id = Guid.NewGuid();
        var esperado = new List<Reporte>
        {
            new() { AtraccionId = atraccion1Id, NombreAtraccion = "Montaña Rusa", CantidadVisitas = 7 },
            new() { AtraccionId = atraccion2Id, NombreAtraccion = "Casa del Terror", CantidadVisitas = 3 }
        };
        _visitaServicioMock
            .Setup(s => s.ReporteUsoAtracciones(desde, hasta))
            .Returns(esperado);

        IActionResult actionResult = _controller.GetUsoAtracciones(desde, hasta);

        Assert.IsNotNull(actionResult, "El ActionResult no debería ser null.");
        var ok = actionResult as OkObjectResult;
        Assert.IsNotNull(ok, "Se esperaba un OkObjectResult.");
        Assert.AreEqual(200, ok.StatusCode ?? 200, "Código HTTP esperado 200.");
        var cuerpo = ok.Value as IEnumerable<Reporte>;
        Assert.IsNotNull(cuerpo, "El cuerpo debería ser una colección de Reporte.");
        var lista = cuerpo!.ToList();
        Assert.AreEqual(2, lista.Count, "Cantidad de ítems devueltos no coincide.");
        Assert.AreEqual(atraccion1Id, lista[0].AtraccionId);
        Assert.AreEqual("Montaña Rusa", lista[0].NombreAtraccion);
        Assert.AreEqual(7, lista[0].CantidadVisitas);
        Assert.AreEqual(atraccion2Id, lista[1].AtraccionId);
        Assert.AreEqual("Casa del Terror", lista[1].NombreAtraccion);
        Assert.AreEqual(3, lista[1].CantidadVisitas);
        _visitaServicioMock.Verify(s => s.ReporteUsoAtracciones(desde, hasta), Times.Once);
        _visitaServicioMock.VerifyNoOtherCalls();
    }
}
