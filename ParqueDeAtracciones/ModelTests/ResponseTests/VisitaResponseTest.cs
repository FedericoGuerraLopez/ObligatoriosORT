using Dominio;
using Modelos.Response;

namespace ModelTests.ResponseTests;
[TestClass]
public class VisitaResponseTest
{
    [TestMethod]
    public void ConstructorNoVacio_CreaVisitaResponseCorrectamente()
    {
        // pa probar
        var visitaId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var fechaVisita = new DateTime(2025, 1, 1, 15, 30, 0);
        var salio = true;

        var visita = new Visita
        {
            Id = visitaId,
            UsuarioId = usuarioId,
            AtraccionId = atraccionId,
            FechaVisita = fechaVisita,
            Salio = salio
        };

        var resultado = new VisitaResponse(visita);

        Assert.AreEqual(visitaId, resultado.VisitaId);
        Assert.AreEqual(usuarioId, resultado.UsuarioId);
        Assert.AreEqual(atraccionId, resultado.AtraccionId);
        Assert.AreEqual(fechaVisita, resultado.FechaVisita);
        Assert.AreEqual(salio, resultado.Salio);
        Assert.IsInstanceOfType<VisitaResponse>(resultado);
    }

    [TestMethod]
    public void Setters_PermiteModificarPropiedades()
    {
        var visita = new Visita();
        var response = new VisitaResponse(visita);

        var nuevoVisitaId = Guid.NewGuid();
        var nuevoUsuarioId = Guid.NewGuid();
        var nuevoAtraccionId = Guid.NewGuid();
        var nuevaFecha = new DateTime(2025, 2, 2, 20, 0, 0);
        var nuevoSalio = true;

        response.VisitaId = nuevoVisitaId;
        response.UsuarioId = nuevoUsuarioId;
        response.AtraccionId = nuevoAtraccionId;
        response.FechaVisita = nuevaFecha;
        response.Salio = nuevoSalio;

        Assert.AreEqual(nuevoVisitaId, response.VisitaId);
        Assert.AreEqual(nuevoUsuarioId, response.UsuarioId);
        Assert.AreEqual(nuevoAtraccionId, response.AtraccionId);
        Assert.AreEqual(nuevaFecha, response.FechaVisita);
        Assert.AreEqual(nuevoSalio, response.Salio);
    }
}
