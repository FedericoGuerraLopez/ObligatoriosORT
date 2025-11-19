using Modelos.Response;

namespace ModelTests.ResponseTests;
[TestClass]
public class PuntuacionHistorialResponseTest
{
    [TestMethod]
    public void ConstructorVacio_CreaResponseConValoresPorDefecto()
    {
        var response = new PuntuacionHistorialResponse();

        Assert.AreEqual(default(DateTime), response.FechaHora);
        Assert.AreEqual(string.Empty, response.Origen);
        Assert.AreEqual(string.Empty, response.Detalle);
        Assert.AreEqual(0, response.Puntos);
        Assert.AreEqual(string.Empty, response.Estrategia);
        Assert.IsInstanceOfType<PuntuacionHistorialResponse>(response);
    }

    [TestMethod]
    public void Setters_PermiteModificarPropiedades()
    {
        var response = new PuntuacionHistorialResponse();

        var fecha = new DateTime(2025, 1, 1, 12, 0, 0);
        var origen = "Atracción";
        var detalle = "Subió a la montaña rusa";
        var puntos = 50;
        var estrategia = "PorHora";

        response.FechaHora = fecha;
        response.Origen = origen;
        response.Detalle = detalle;
        response.Puntos = puntos;
        response.Estrategia = estrategia;

        Assert.AreEqual(fecha, response.FechaHora);
        Assert.AreEqual(origen, response.Origen);
        Assert.AreEqual(detalle, response.Detalle);
        Assert.AreEqual(puntos, response.Puntos);
        Assert.AreEqual(estrategia, response.Estrategia);
    }
}
