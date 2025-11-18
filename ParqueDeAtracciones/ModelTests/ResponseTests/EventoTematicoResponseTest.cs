using Dominio;
using Modelos.Response;

namespace ModelTests.ResponseTests;

[TestClass]
public class EventoTematicoResponseTest
{
    [TestMethod]
    public void ConstructorCompleto_CreaResponseCorrectamente()
    {
        var id = Guid.NewGuid();
        var nombre = "Halloween";
        var fecha = new DateTime(2025, 10, 31, 20, 0, 0);
        var aforo = 200;
        var costo = 150;

        var atraccion1 = new Atraccion("A1", "Simulador", 10, 5, 10, "Desc1");
        var atraccion2 = new Atraccion("A2", "Simulador", 12, 3, 8, "Desc2");

        var evento = new EventoTematico
        {
            Id = id,
            Nombre = nombre,
            FechaHora = fecha,
            Aforo = aforo,
            CostoAdicional = costo,
            Atracciones = new List<Atraccion> { atraccion1, atraccion2 }
        };

        var response = new EventosTematicosResponse(evento);

        Assert.AreEqual(id, response.Id);
        Assert.AreEqual(nombre, response.Nombre);
        Assert.AreEqual(fecha, response.FechaHora);
        Assert.AreEqual(aforo, response.Aforo);
        Assert.AreEqual(costo, response.CostoAdicional);
        Assert.AreEqual(2, response.Atracciones.Count);
        Assert.AreEqual(atraccion1.Id, response.Atracciones[0].Id);
        Assert.AreEqual(atraccion2.Id, response.Atracciones[1].Id);
    }

    [TestMethod]
    public void Setters_PermiteModificarPropiedades()
    {
        var evento = new EventoTematico { Atracciones = new List<Atraccion>() };

        var response = new EventosTematicosResponse(evento);

        var nuevoId = Guid.NewGuid();
        var nuevoNombre = "Navidad";
        var nuevaFecha = new DateTime(2025, 12, 24, 18, 0, 0);
        var nuevoAforo = 300;
        var nuevoCosto = 200;
        var nuevasAtracciones = new List<AtraccionResponse>
        {
            new AtraccionResponse(new Atraccion("X", "Simulador", 5, 1, 2, "d"))
        };

        response.Id = nuevoId;
        response.Nombre = nuevoNombre;
        response.FechaHora = nuevaFecha;
        response.Aforo = nuevoAforo;
        response.CostoAdicional = nuevoCosto;
        response.Atracciones = nuevasAtracciones;

        Assert.AreEqual(nuevoId, response.Id);
        Assert.AreEqual(nuevoNombre, response.Nombre);
        Assert.AreEqual(nuevaFecha, response.FechaHora);
        Assert.AreEqual(nuevoAforo, response.Aforo);
        Assert.AreEqual(nuevoCosto, response.CostoAdicional);
        Assert.AreEqual(nuevasAtracciones, response.Atracciones);
    }
}
