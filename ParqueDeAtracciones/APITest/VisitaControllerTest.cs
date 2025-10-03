using Microsoft.AspNetCore.Mvc;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;
[TestClass]
public class VisitaControllerTest
{
    
    private static Mock<IVisitaServicio> _visitaMock = new(MockBehavior.Strict);
    private VisitasController _controllerVisitas = null!;
    private CrearVisitaRequest _request = null!;
    private Visita _visita = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _visitaMock = new Mock<IVisitaServicio>(MockBehavior.Strict);
        _controllerVisitas = new VisitasController(_visitaMock.Object);

        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        _request = new CrearVisitaRequest(usuarioId, atraccionId);
        _visita = new Visita(usuarioId, atraccionId, new DateTime(2025, 10, 03, 12, 0, 0, DateTimeKind.Utc));
    }

    [TestMethod]
    public void CrearVisita_LlamaCorrectamenteAlServicio_EntoncesRetornaCreadoCorrectamente()
    {
        var id = Guid.NewGuid();

        _visitaMock.Setup(s => s.CrearVisita(_request.UsuarioId, _request.AtraccionId)).Returns(id);
        _visitaMock.Setup(s => s.ObtenerVisita(id)).Returns(_visita);

        IActionResult? controllerResponde = _controllerVisitas.Crear(_request);

        Assert.IsInstanceOfType(controllerResponde, typeof(CreatedAtActionResult));

        var created = controllerResponde as CreatedAtActionResult;
        Assert.IsNotNull(created);
        Assert.AreEqual(nameof(VisitaController.ObtenerPorId), created.ActionName);

        var body = created.Value as VisitaResponse;
        Assert.IsNotNull(body);
        Assert.AreEqual(id, body.Id);
        Assert.AreEqual(_request.UsuarioId, body.UsuarioId);
        Assert.AreEqual(_request.AtraccionId, body.AtraccionId);

        _visitaMock.Verify(s => s.CrearVisita(_request.UsuarioId, _request.AtraccionId), Times.Once);
        _visitaMock.Verify(s => s.ObtenerVisita(id), Times.Once);
        _visitaMock.VerifyNoOtherCalls();
    }

}
