using Dominio;
using Modelos.Request;

namespace ModelTests.RequestTests;

[TestClass]
public class AtraccionRequestTest
{
    [TestMethod]
    public void ConstructorNoVacio_CreaAtraccionRequestCorrectamente()
    {
        var nombre = "nombre de la atraccion request";
        var tipo = "tipo";
        var descripcion = "descripcion";
        var result = new AtraccionRequest(nombre, tipo, descripcion, 5, 4, 3, 0);
        Assert.AreEqual(nombre, result.Nombre);
        Assert.AreEqual(tipo, result.Tipo);
        Assert.AreEqual(descripcion, result.Descripcion);
        Assert.AreEqual(5, result.CapacidadMaxima);
        Assert.AreEqual(0, result.CantIncidencias);
        Assert.AreEqual(3, result.AforoActual);
        Assert.AreEqual(4, result.EdadMinima);
        Assert.IsInstanceOfType<AtraccionRequest>(result);
    }

    [TestMethod]
    public void ToEntity_DevuleveUnaAtraccionConLosDatosCorrectos()
    {
        var nombre = "nombre de la atraccion request";
        var tipo = "Simulador";
        var descripcion = "descripcion";
        var atrReq = new AtraccionRequest(nombre, tipo, descripcion, 5, 4, 3, 0);
        Atraccion result = atrReq.ToEntity();
        Assert.AreEqual(nombre, result.Nombre);
        Assert.AreEqual(tipo, result.Tipo);
        Assert.AreEqual(descripcion, result.Descripcion);
        Assert.AreEqual(5, result.CapacidadMaxima);
        Assert.AreEqual(4, result.EdadMinima);
        Assert.AreEqual(3, result.AforoActual);
        Assert.AreEqual(0, result.CantidadIncidencias);
        Assert.IsInstanceOfType<Atraccion>(result);
    }
}
