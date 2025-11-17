using Dominio;
using Microsoft.AspNetCore.Mvc;
using Modelos.Request;
using Moq;
using ParqueDeAtracciones.WebApi.Controllers;
using Servicios.Interfaces;

namespace APITest;

[TestClass]
public class RecompensaControllerTest
{
    private static Mock<IRecompensaServicio> _recompensaMock = new(MockBehavior.Strict);
    private RecompensaRequest _recompensaRequest = null!;
    private RecompensaController _controllerRecompensa = null!;
    private Recompensa _recompensa1 = null!;
    private Recompensa _recompensa2 = null!;

    [TestInitialize]
    public void OnInitialized()
    {
        _recompensaMock = new Mock<IRecompensaServicio>(MockBehavior.Strict);

        _recompensaRequest = new RecompensaRequest
        {
            Nombre = "FastPass",
            Descripcion = "Fila rápida por 1 día",
            CostoPuntos = 200,
            CantidadDisponible = 10,
            NivelMembresiaRequerido = "Estandar"
        };

        _recompensa1 = new Recompensa
        {
            Id = Guid.NewGuid(),
            Nombre = "FastPass",
            Descripcion = "Acceso prioritario",
            CostoPuntos = 100,
            CantidadDisponible = 10,
            NivelMembresiaRequerido = "VIP"
        };

        _recompensa2 = new Recompensa
        {
            Id = Guid.NewGuid(),
            Nombre = "Combo Snacks",
            Descripcion = "Pop + Nachos",
            CostoPuntos = 80,
            CantidadDisponible = 5,
            NivelMembresiaRequerido = null
        };

        _controllerRecompensa = new RecompensaController(_recompensaMock.Object);
    }

    [TestMethod]
    public void AgregarRecompensa_LlamaCorrectamenteAlServicio_EntoncesRetornaCreadoCorrectamente()
    {
        var ret = Guid.NewGuid();
        _recompensaMock
            .Setup(s => s.CrearRecompensa(It.IsAny<Recompensa>()))
            .Returns(ret);

        IActionResult response = _controllerRecompensa.AgregarRecompensa(_recompensaRequest);

        Assert.IsInstanceOfType(response, typeof(CreatedResult));
        _recompensaMock.Verify(s => s.CrearRecompensa(It.IsAny<Recompensa>()), Times.Once);
    }

    [TestMethod]
    public void CanjearRecompensa_LlamaCorrectamenteAlServicio_EntoncesRetornaCreadoCorrectamente()
    {
        var recompensaId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var canjeRequest = new CanjeRequest { UsuarioId = usuarioId };
        var canjeId = Guid.NewGuid();

        _recompensaMock
            .Setup(s => s.CanjearRecompensa(usuarioId, recompensaId))
            .Returns(canjeId);

        IActionResult response = _controllerRecompensa.CanjearRecompensa(recompensaId, canjeRequest);

        Assert.IsInstanceOfType(response, typeof(CreatedResult));
        _recompensaMock.Verify(s => s.CanjearRecompensa(usuarioId, recompensaId), Times.Once);
    }

    [TestMethod]
    public void ObtenerRecompensas_CuandoHay_RetornaOkConLista()
    {
        _recompensaMock
            .Setup(s => s.ObtenerRecompensas())
            .Returns([_recompensa1, _recompensa2]);

        IActionResult respuesta = _controllerRecompensa.ObtenerRecompensas();

        var ok = respuesta as OkObjectResult;

        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
        var lista = ok.Value as IEnumerable<Recompensa>;
        Assert.IsNotNull(lista);
        var arr = lista.ToArray();
        Assert.AreEqual(2, arr.Length);
        CollectionAssert.AreEquivalent(
            new[] { "FastPass", "Combo Snacks" },
            arr.Select(x => x.Nombre).ToArray());
        _recompensaMock.Verify(s => s.ObtenerRecompensas(), Times.Once);
        _recompensaMock.VerifyNoOtherCalls();
    }
}
