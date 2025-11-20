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
        var nombre = "Incidencia técnica";
        var descripcion = "Falla en motor principal";
        var fechaHoraInicio = new DateTime(2025, 11, 5, 10, 30, 0);
        var duracionMinutos = 120;
        var atraccionId = Guid.NewGuid();

        var request = new IncidenciaRequest(nombre, descripcion, duracionMinutos,
            fechaHoraInicio, atraccionId);

        var nombreObtenido = request.Nombre;
        var descripcionObtenida = request.Descripcion;
        var fechaHoraInicioObtenida = request.FechaHoraInicio;
        var duracionMinutosObtenida = request.DuracionMinutos;
        var atraccionIdObtenida = request.AtraccionId;
        Assert.AreEqual(nombre, nombreObtenido);
        Assert.AreEqual(descripcion, descripcionObtenida);
        Assert.AreEqual(fechaHoraInicio, fechaHoraInicioObtenida);
        Assert.AreEqual(duracionMinutos, duracionMinutosObtenida);
        Assert.AreEqual(atraccionId, atraccionIdObtenida);
    }

    [TestMethod]
    public void ToEntity_ConvertirRequestAEntidad_DeberiaCrearIncidenciaConLosMismosValores()
    {
        var nombre = "Mantenimiento preventivo";
        var descripcion = "Revisión trimestral de seguridad";
        var fechaHoraInicio = new DateTime(2025, 11, 15, 8, 30, 0);
        var duracionMinutos = 150;
        var atraccionId = Guid.NewGuid();
        var request = new IncidenciaRequest(nombre, descripcion, duracionMinutos,
            fechaHoraInicio, atraccionId);

        var incidencia = request.ToEntity();

        Assert.IsNotNull(incidencia);
        Assert.AreEqual(nombre, incidencia.Nombre);
        Assert.AreEqual(descripcion, incidencia.Descripcion);
        Assert.AreEqual(fechaHoraInicio, incidencia.FechaHoraInicio);
        Assert.AreEqual(duracionMinutos, incidencia.Duracion);
        Assert.AreEqual(atraccionId, incidencia.AtraccionId);
        Assert.AreNotEqual(Guid.Empty, incidencia.Id);
    }
}
