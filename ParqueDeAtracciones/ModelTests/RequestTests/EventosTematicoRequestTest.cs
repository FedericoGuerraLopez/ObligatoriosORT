using Dominio;
using Modelos.Request;

namespace ModelTests.RequestTests;

[TestClass]
public class EventosTematicoRequestTest
{
    [TestMethod]
    public void ConstructorNoVacio_CreaEventoTematicoRequestCorrectamente()
    {
        var nombre = "Evento Hombre percha";
        DateTime fechaHora = DateTime.Today;
        var costoAdicional = 333;
        var aforo = 321;
        var resultado = new EventosTematicosRequest(nombre, fechaHora, aforo, costoAdicional, []);
        Assert.AreEqual(nombre, resultado.Nombre);
        Assert.AreEqual(fechaHora, resultado.FechaHora);
        Assert.AreEqual(costoAdicional, resultado.CostoAdicional);
        Assert.AreEqual(aforo, resultado.Aforo);
        Assert.IsNotNull(resultado.Atracciones);
    }

    [TestMethod]
    public void ToEntity_DevuelveCorrectamente()
    {
        var nombre = "Evento Hombre percha";
        DateTime fechaHora = DateTime.Today;
        var costoAdicional = 333;
        var aforo = 321;
        var evento = new EventosTematicosRequest(nombre, fechaHora, aforo, costoAdicional, []);
        evento.Nombre = nombre;
        evento.FechaHora = fechaHora;
        evento.CostoAdicional = costoAdicional;
        evento.Aforo = aforo;
        EventoTematico resultado = evento.ToEntity();
        Assert.AreEqual(nombre, resultado.Nombre);
        Assert.AreEqual(fechaHora, resultado.FechaHora);
        Assert.AreEqual(costoAdicional, resultado.CostoAdicional);
        Assert.AreEqual(aforo, resultado.Aforo);
        Assert.IsNotNull(resultado.Atracciones);
    }
}
