using Dominio;
using Modelos.Request;

namespace TestModelosEventos;

[TestClass]
public class EventoTematicoRequestTest
{
    [TestMethod]
    public void ConstructorNoNulo_CreaCorrectamente()
    {
        var nombre = "Evento Hombre percha";
        var fechaHora = DateTime.Today;
        var costoAdicional = 333;
        var aforo = 321;
        EventosTematicosRequest resultado = new EventosTematicosRequest(nombre, fechaHora, aforo, costoAdicional, new List<Atraccion>());
        Assert.AreEqual(nombre, resultado.Nombre);
        Assert.AreEqual(fechaHora, resultado.FechaHora);
        Assert.AreEqual(costoAdicional, resultado.CostoAdicional);
        Assert.AreEqual(aforo, resultado.Aforo);
        Assert.IsNotNull(resultado.Atracciones);
    }
}
