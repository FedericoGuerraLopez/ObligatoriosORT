using Dominio;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;
[TestClass]

public class ReporteControllerTest
{
    private Mock<IVisitaServicio> _visitaServicioMock = null!;
        private ReporteController _controller = null!;

        [TestInitialize]
        public void Setup()
        {
            _visitaServicioMock = new Mock<IVisitaServicio>(MockBehavior.Strict);
            _controller = new ReporteController(_visitaServicioMock.Object);
        }

        [TestMethod]
        public void GetUsoAtracciones_ValidRange_ReturnsOkWithData()
        {
            // Arrange
            var desde = new DateTime(2025, 01, 01);
            var hasta = new DateTime(2025, 01, 31);

            var a1 = Guid.NewGuid();
            var a2 = Guid.NewGuid();

            var esperado = new List<Reporte>
            {
                new Reporte { AtraccionId = a1, NombreAtraccion = "Montaña Rusa", CantidadVisitas = 7 },
                new Reporte { AtraccionId = a2, NombreAtraccion = "Casa del Terror", CantidadVisitas = 3 }
            };

            _visitaServicioMock
                .Setup(s => s.ReporteUsoAtracciones(desde, hasta))
                .Returns(esperado);

            // Act
            var actionResult = _controller.GetUsoAtracciones(desde, hasta);

            // Assert
            Assert.IsNotNull(actionResult, "El ActionResult no debería ser null.");

            var ok = actionResult as OkObjectResult;
            Assert.IsNotNull(ok, "Se esperaba un OkObjectResult.");
            Assert.AreEqual(200, ok.StatusCode ?? 200, "Código HTTP esperado 200.");

            var cuerpo = ok.Value as IEnumerable<Reporte>;
            Assert.IsNotNull(cuerpo, "El cuerpo debería ser una colección de Reporte.");

            var lista = cuerpo!.ToList();
            Assert.AreEqual(2, lista.Count, "Cantidad de ítems devueltos no coincide.");

            Assert.AreEqual(a1, lista[0].AtraccionId);
            Assert.AreEqual("Montaña Rusa", lista[0].NombreAtraccion);
            Assert.AreEqual(7, lista[0].CantidadVisitas);

            Assert.AreEqual(a2, lista[1].AtraccionId);
            Assert.AreEqual("Casa del Terror", lista[1].NombreAtraccion);
            Assert.AreEqual(3, lista[1].CantidadVisitas);

            _visitaServicioMock.Verify(s => s.ReporteUsoAtracciones(desde, hasta), Times.Once);
            _visitaServicioMock.VerifyNoOtherCalls();
        }
}
