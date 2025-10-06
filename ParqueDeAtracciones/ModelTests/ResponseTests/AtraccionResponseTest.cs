using Dominio;
using Modelos.Response;

namespace ModelTests.ResponseTests;

[TestClass]
public class AtraccionResponseTest
{
    [TestMethod]
    public void ConstructorNoVacio_CreaAtraccionResponseCorrectamente()
    {
        var nombre = "nombre de la atraccion request";
        var tipo = "Simulador";
        var descripcion = "descripcion";
        var atraccion = new Atraccion(nombre, tipo, 4, 3, 5, descripcion, 0);
        var resultado = new AtraccionResponse(atraccion);
        Assert.AreEqual(nombre, resultado.Nombre);
        Assert.AreEqual(tipo, resultado.Tipo);
        Assert.AreEqual(descripcion, resultado.Descripcion);
        Assert.AreEqual(5, resultado.CapacidadMaxima);
        Assert.AreEqual(0, resultado.CantIncidencias);
        Assert.AreEqual(3, resultado.AforoActual);
        Assert.AreEqual(4, resultado.EdadMinima);
        Assert.IsInstanceOfType<DateTime>(resultado.FechaCreado);
        Assert.IsInstanceOfType<AtraccionResponse>(resultado);
    }

    [TestMethod]
    public void Setters_PermiteModificarPropiedades()
    {
        var atraccion = new Atraccion();
        var response = new AtraccionResponse(atraccion);
        response.Nombre = "Nuevo Nombre";
        response.Tipo = "Espectaculo";
        response.Descripcion = "Nueva descripción";
        response.CapacidadMaxima = 100;
        response.EdadMinima = 18;
        response.AforoActual = 50;
        response.CantIncidencias = 3;
        Assert.AreEqual("Nuevo Nombre", response.Nombre);
        Assert.AreEqual("Espectaculo", response.Tipo);
        Assert.AreEqual("Nueva descripción", response.Descripcion);
        Assert.AreEqual(100, response.CapacidadMaxima);
        Assert.AreEqual(18, response.EdadMinima);
        Assert.AreEqual(50, response.AforoActual);
        Assert.AreEqual(3, response.CantIncidencias);
    }
}
