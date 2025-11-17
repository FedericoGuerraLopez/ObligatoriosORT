using Dominio;
using Modelos.Response;

namespace ModelTests.ResponseTests;

[TestClass]
public class IncidenciaResponseTest
{
    [TestMethod]
    public void IncidenciaResponse_SetearPropiedades_DeberiaAsignarCorrectamente()
    {
        var idEsperado = Guid.NewGuid();
        var nombreEsperado = "Mantenimiento";
        var descripcionEsperada = "Revisión general";
        var fechaHoraInicioEsperada = new DateTime(2025, 11, 10, 9, 0, 0);
        var duracionMinutosEsperada = 240;
        var atraccionIdEsperada = Guid.NewGuid();
        var fechaHoraFinEsperada = new DateTime(2025, 11, 10, 13, 0, 0);
        var incidencia = new Incidencia(nombreEsperado, descripcionEsperada, duracionMinutosEsperada, fechaHoraInicioEsperada, atraccionIdEsperada);

        var response = new IncidenciaResponse(incidencia);

        response.Id = idEsperado;
        response.Nombre = nombreEsperado;
        response.Descripcion = descripcionEsperada;
        response.FechaHoraInicio = fechaHoraInicioEsperada;
        response.DuracionMinutos = duracionMinutosEsperada;
        response.AtraccionId = atraccionIdEsperada;
        response.FechaHoraFin = fechaHoraFinEsperada;
        Assert.AreEqual(idEsperado, response.Id);
        Assert.AreEqual(nombreEsperado, response.Nombre);
        Assert.AreEqual(descripcionEsperada, response.Descripcion);
        Assert.AreEqual(fechaHoraInicioEsperada, response.FechaHoraInicio);
        Assert.AreEqual(duracionMinutosEsperada, response.DuracionMinutos);
        Assert.AreEqual(atraccionIdEsperada, response.AtraccionId);
        Assert.AreEqual(fechaHoraFinEsperada, response.FechaHoraFin);
    }

    [TestMethod]
    public void IncidenciaResponse_ObtenerPropiedades_DeberiaRetornarValoresDelConstructor()
    {
        var fechaHoraInicio = new DateTime(2025, 11, 5, 10, 0, 0);
        var duracionMinutos = 90;
        var atraccionId = Guid.NewGuid();

        var incidencia = new Incidencia(
            "Falla eléctrica",
            "Corte de energía en sector A",
            duracionMinutos,
            fechaHoraInicio,
            atraccionId);

        var response = new IncidenciaResponse(incidencia);

        Assert.AreEqual(incidencia.Id, response.Id);
        Assert.AreEqual(incidencia.Nombre, response.Nombre);
        Assert.AreEqual(incidencia.Descripcion, response.Descripcion);
        Assert.AreEqual(incidencia.FechaHoraInicio, response.FechaHoraInicio);
        Assert.AreEqual(incidencia.Duracion, response.DuracionMinutos);
        Assert.AreEqual(incidencia.AtraccionId, response.AtraccionId);
        Assert.AreEqual(incidencia.ObtenerFechaHoraFin(), response.FechaHoraFin);
    }
}
