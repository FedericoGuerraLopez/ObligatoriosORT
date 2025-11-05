using Modelos.Request;

namespace ModelTests.RequestTests;

[TestClass]
public class IncidenciaRequestTest
{
    [TestMethod]
    public void IncidenciaRequest_SetearPropiedades_DeberiaAsignarCorrectamente()
    {
        var nombreEsperado = "Mantenimiento preventivo";
        var descripcionEsperada = "Revisión mensual de sistemas";
        var fechaHoraInicioEsperada = new DateTime(2025, 11, 10, 14, 0, 0);
        var duracionMinutosEsperada = 180;
        var atraccionIdEsperada = Guid.NewGuid();
        var request = new IncidenciaRequest(nombreEsperado, descripcionEsperada, duracionMinutosEsperada,
            fechaHoraInicioEsperada, atraccionIdEsperada);
        request.Nombre = nombreEsperado;
        request.Descripcion = descripcionEsperada;
        request.FechaHoraInicio = fechaHoraInicioEsperada;
        request.DuracionMinutos = duracionMinutosEsperada;
        request.AtraccionId = atraccionIdEsperada;
        Assert.AreEqual(nombreEsperado, request.Nombre);
        Assert.AreEqual(descripcionEsperada, request.Descripcion);
        Assert.AreEqual(fechaHoraInicioEsperada, request.FechaHoraInicio);
        Assert.AreEqual(duracionMinutosEsperada, request.DuracionMinutos);
        Assert.AreEqual(atraccionIdEsperada, request.AtraccionId);
    }

    [TestMethod]
    public void IncidenciaRequest_ObtenerPropiedades_DeberiaRetornarValoresAsignados()
    {
        throw new NotImplementedException();
    }
}
