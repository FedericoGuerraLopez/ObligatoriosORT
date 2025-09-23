using Dominio;
using Modelos.Response;

namespace ModelTests.ResponseTests;

[TestClass]
public class EventoTematicoResponseTest
{
    [TestMethod]
    public void ConstructorNoNulo_CreaCorrectamente()
    {
        var nombre = "Evento Hombre percha";
        var fechaHora = DateTime.Today;
        var costoAdicional = 333;
        var aforo = 321;
        EventoTematico eventos = new EventoTematico(nombre, fechaHora, aforo, costoAdicional);
        var resultado = new EventosTematicosResponse(eventos);
        Assert.AreEqual(nombre, resultado.Nombre);
        Assert.AreEqual(fechaHora, resultado.FechaHora);
        Assert.AreEqual(costoAdicional, resultado.CostoAdicional);
        Assert.AreEqual(aforo, resultado.Aforo);
        Assert.IsNotNull(resultado.Atracciones);
    }
}
