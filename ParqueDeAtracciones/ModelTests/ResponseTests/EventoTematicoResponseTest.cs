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
        DateTime fechaHora = DateTime.Today;
        var costoAdicional = 333;
        var aforo = 321;
        var eventos = new EventoTematico(nombre, fechaHora, aforo, costoAdicional);
        var resultado = new EventosTematicosResponse(eventos);
        resultado.Nombre = nombre;
        resultado.FechaHora = fechaHora;
        resultado.CostoAdicional = costoAdicional;
        resultado.Aforo = aforo;
        var atraccion = new List<Atraccion>();
        resultado.Atracciones = atraccion;
        Assert.AreEqual(nombre, resultado.Nombre);
        Assert.AreEqual(fechaHora, resultado.FechaHora);
        Assert.AreEqual(costoAdicional, resultado.CostoAdicional);
        Assert.AreEqual(aforo, resultado.Aforo);
        Assert.IsNotNull(resultado.Atracciones);
    }
}
