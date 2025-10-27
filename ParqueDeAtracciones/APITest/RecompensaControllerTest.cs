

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
    private Recompensa _recompensa = null!;
    private RecompensaRequest _recompensaRequest = null!;
    private RecompensaController _controllerRecompensa = null!;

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

        _controllerRecompensa = new RecompensaController(_recompensaMock.Object);
        _recompensa = new Recompensa();
    }

    [TestMethod]
    public void AgregarRecompensa_LlamaCorrectamenteAlServicio_EntoncesRetornaCreadoCorrectamente()
    {
        var ret = Guid.NewGuid();
        _recompensaMock
            .Setup(s => s.CrearRecompensa(It.IsAny<Recompensa>()))
            .Returns(ret);

        IActionResult? response = _controllerRecompensa.AgregarRecompensa(_recompensaRequest);

        Assert.IsInstanceOfType(response, typeof(CreatedResult));
        _recompensaMock.Verify(s => s.CrearRecompensa(It.IsAny<Recompensa>()), Times.Once);
    }

    [TestMethod]
    public void CanjearRecompensa_LlamaCorrectamenteAlServicio_EntoncesRetornaCreadoCorrectamente()
    {
        var recompensaId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var req = new CanjeRequest { UsuarioId = usuarioId };
        var canjeId = Guid.NewGuid();

        _recompensaMock
            .Setup(s => s.CanjearRecompensa(usuarioId, recompensaId))
            .Returns(canjeId);

        IActionResult? response = _controllerRecompensa.CanjearRecompensa(recompensaId, req);

        Assert.IsInstanceOfType(response, typeof(CreatedResult));
        _recompensaMock.Verify(s => s.CanjearRecompensa(usuarioId, recompensaId), Times.Once);
    }
}
