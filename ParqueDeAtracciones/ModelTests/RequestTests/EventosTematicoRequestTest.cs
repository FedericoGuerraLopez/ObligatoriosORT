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
        var atraccionesIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };

        var resultado = new EventosTematicosRequest(nombre, fechaHora, aforo, costoAdicional, atraccionesIds);

        Assert.AreEqual(nombre, resultado.Nombre);
        Assert.AreEqual(fechaHora, resultado.FechaHora);
        Assert.AreEqual(costoAdicional, resultado.CostoAdicional);
        Assert.AreEqual(aforo, resultado.Aforo);
        Assert.IsNotNull(resultado.AtraccionesIds);
        Assert.AreEqual(2, resultado.AtraccionesIds.Count);
    }

    [TestMethod]
    public void ToEntity_DevuelveEventoSinAtracciones()
    {
        var nombre = "Evento Hombre percha";
        DateTime fechaHora = DateTime.Today;
        var costoAdicional = 333;
        var aforo = 321;
        var atraccionesIds = new List<Guid> { Guid.NewGuid() };
        var evento = new EventosTematicosRequest(nombre, fechaHora, aforo, costoAdicional, atraccionesIds);

        EventoTematico resultado = evento.ToEntity();

        Assert.AreEqual(nombre, resultado.Nombre);
        Assert.AreEqual(fechaHora, resultado.FechaHora);
        Assert.AreEqual(costoAdicional, resultado.CostoAdicional);
        Assert.AreEqual(aforo, resultado.Aforo);
        Assert.IsNotNull(resultado.Atracciones);
        Assert.AreEqual(0, resultado.Atracciones.Count);
    }

    [TestMethod]
    public void Constructor_ConListaVaciaDeAtracciones_CreaCorrectamente()
    {
        var nombre = "Evento sin atracciones";

        var request = new EventosTematicosRequest(nombre, DateTime.Today, 100, 50, []);

        Assert.AreEqual(nombre, request.Nombre);
        Assert.IsNotNull(request.AtraccionesIds);
        Assert.AreEqual(0, request.AtraccionesIds.Count);
    }

    [TestMethod]
    public void EventosTematicosRequest_CuandoUsoSetters_EntoncesAsignaCorrectamente()
    {
        var request = new EventosTematicosRequest("a", DateTime.Today, 1, 1, []);

        request.Nombre = "Renuncia de Peirano";
        request.FechaHora = new DateTime(2025, 10, 31);
        request.Aforo = 500;
        request.CostoAdicional = 150;
        request.AtraccionesIds = [Guid.NewGuid(), Guid.NewGuid()];

        Assert.AreEqual("Renuncia de Peirano", request.Nombre);
        Assert.AreEqual(new DateTime(2025, 10, 31), request.FechaHora);
        Assert.AreEqual(500, request.Aforo);
        Assert.AreEqual(150, request.CostoAdicional);
        Assert.AreEqual(2, request.AtraccionesIds.Count);
    }
}
