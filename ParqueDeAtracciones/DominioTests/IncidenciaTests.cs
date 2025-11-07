using Dominio;
namespace DominioTests;

[TestClass]
public class IncidenciaTests
{
    [TestMethod]
    public void NuevaIncidencia_CuandoConstructorNoEsNulo_EntoncesEsCreado()
    {
        var incidencia = new Incidencia();
        Assert.IsNotNull(incidencia);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevaIncidencia_CuandoNombreEsNulo_EntoncesLanzaExcepcion()
    {
        var incidencia = new Incidencia();
        incidencia.Nombre = null!;
    }

    [TestMethod]
    public void NuevaIncidencia_CuandoNombreEsValido_EntoncesSeAsignaCorrectamente()
    {
        var incidencia = new Incidencia();
        var nombreEsperado = "cambioNombre";
        incidencia.Nombre = nombreEsperado;
        Assert.AreEqual(nombreEsperado, incidencia.Nombre);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevaIncidencia_CuandoDescripcionEsNulo_EntoncesLanzaExcepcion()
    {
        var incidencia = new Incidencia();
        incidencia.Descripcion = null!;
    }

    [TestMethod]
    public void NuevaIncidencia_CuandoDescripcionEsValida_EntoncesSeAsignaCorrectamente()
    {
        var incidencia = new Incidencia();
        var descripcionEsperado = "cambioDescripcion";
        incidencia.Descripcion = descripcionEsperado;
        Assert.AreEqual(descripcionEsperado, incidencia.Descripcion);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaIncidencia_CuandoDuracionEsMenorQueUno_EntoncesLanzaExcepcion()
    {
        var incidencias = new Incidencia();
        incidencias.Duracion = 0;
    }

    [TestMethod]
    public void NuevaIncidencia_CuandoDuracionEsValida_EntoncesLanzaExcepcion()
    {
        var incidencia = new Incidencia();
        var duracionEsperado = 100;
        incidencia.Duracion = duracionEsperado;
        Assert.AreEqual(duracionEsperado, incidencia.Duracion);
    }

    [TestMethod]
    public void NuevaIncidencia_CuandoSeAsignaFechaValida_EntoncesSeAsignaCorrectamente()
    {
        var incidencia = new Incidencia();
        var fechaEsperada = new DateTime(2025, 11, 15, 14, 30, 0);
        incidencia.FechaHoraInicio = fechaEsperada;
        Assert.AreEqual(fechaEsperada, incidencia.FechaHoraInicio);
    }

    [TestMethod]
    public void NuevaIncidencia_CuandoSeAsignaId_EntoncesSeAsignaCorrectamente()
    {
        var incidencia = new Incidencia();
        Assert.AreNotEqual(Guid.Empty, incidencia.Id);
    }

    [TestMethod]
    public void NuevaIncidencia_CuandoConstructorRecibeParametros_EntoncesCreaYAsignaCorrectamente()
    {
        var nombre = "cambioDeTecnico";
        var descripcion = "VolveRepetto";
        var fechaHoraInicio = new DateTime(2025, 11, 15, 14, 30, 0);
        var duracion = 100;
        var atraccionIdEsperado = Guid.NewGuid();
        var incidencia = new Incidencia(nombre, descripcion, duracion, fechaHoraInicio, atraccionIdEsperado);
        Assert.AreEqual(nombre, incidencia.Nombre);
        Assert.AreEqual(descripcion, incidencia.Descripcion);
        Assert.AreEqual(duracion, incidencia.Duracion);
        Assert.AreEqual(fechaHoraInicio, incidencia.FechaHoraInicio);
        Assert.AreEqual(atraccionIdEsperado, incidencia.AtraccionId);
    }

    [TestMethod]
    public void EstaActivaEsInvocado_FechaConsultaDentroDelRango_DeberiaRetornarTrue()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fecha = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidencia = new Incidencia("Test", "Descripción", 120, fecha, atraccionIdEsperado);
        var fechaConsulta = new DateTime(2025, 11, 5, 11, 0, 0);
        var resultado = incidencia.EstaActiva(fechaConsulta);
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void EstaActivaEsInvocada_FechaConsultaExactamenteEnInicio_DeberiaRetornarTrue()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fechaInicio = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidencia = new Incidencia("Test", "Descripción", 60, fechaInicio, atraccionIdEsperado);
        var resultado = incidencia.EstaActiva(fechaInicio);
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void EstaActiva_FechaConsultaExactamenteEnFin_DeberiaRetornarFalse()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fechaInicio = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidencia = new Incidencia("Test", "Descripción", 120, fechaInicio, atraccionIdEsperado);
        var fechaFin = new DateTime(2025, 11, 5, 12, 0, 0);
        var resultado = incidencia.EstaActiva(fechaFin);
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void EstaActiva_FechaConsultaUnMinutoAntes_DeberiaRetornarFalse()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fechaInicio = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidencia = new Incidencia("Test", "Descripción", 60, fechaInicio, atraccionIdEsperado);
        var fechaConsulta = new DateTime(2025, 11, 5, 9, 59, 0);
        var resultado = incidencia.EstaActiva(fechaConsulta);
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void EstaActiva_FechaConsultaUnMinutoDespues_DeberiaRetornarFalse()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fechaInicio = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidencia = new Incidencia("Test", "Descripción", 60, fechaInicio, atraccionIdEsperado);
        var fechaConsulta = new DateTime(2025, 11, 5, 11, 1, 0);
        var resultado = incidencia.EstaActiva(fechaConsulta);
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void EstaActiva_FechaConsultaUnSegundoAntesDeFin_DeberiaRetornarTrue()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fechaInicio = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidencia = new Incidencia("Test", "Descripción", 60, fechaInicio, atraccionIdEsperado);
        var fechaConsulta = new DateTime(2025, 11, 5, 10, 59, 59);
        var resultado = incidencia.EstaActiva(fechaConsulta);
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void EstaActiva_DuracionDeUnMinuto_DeberiaFuncionarCorrectamente()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fechaInicio = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidencia = new Incidencia("Test", "Descripción", 1, fechaInicio, atraccionIdEsperado);
        var dentroDelRango = new DateTime(2025, 11, 5, 10, 0, 30);
        var fueraDelRango = new DateTime(2025, 11, 5, 10, 1, 0);
        Assert.IsTrue(incidencia.EstaActiva(dentroDelRango));
        Assert.IsFalse(incidencia.EstaActiva(fueraDelRango));
    }

    [TestMethod]
    public void EstaActiva_DuracionDe24Horas_DeberiaFuncionarCorrectamente()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fechaInicio = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidencia = new Incidencia("Test", "Descripción", 1440, fechaInicio, atraccionIdEsperado);
        var medioDia = new DateTime(2025, 11, 5, 22, 0, 0);
        var exactamente24Horas = new DateTime(2025, 11, 6, 10, 0, 0);
        Assert.IsTrue(incidencia.EstaActiva(medioDia));
        Assert.IsFalse(incidencia.EstaActiva(exactamente24Horas));
    }

    [TestMethod]
    public void EstaActiva_IncidenciaQueCruzaMedianoche_DeberiaFuncionarCorrectamente()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fechaInicio = new DateTime(2025, 11, 5, 23, 0, 0);
        var incidencia = new Incidencia("Test", "Descripción", 120, fechaInicio, atraccionIdEsperado);
        var antesDeMedianoche = new DateTime(2025, 11, 5, 23, 59, 0);
        var despuesDeMedianoche = new DateTime(2025, 11, 6, 0, 1, 0);
        var despuesDeFin = new DateTime(2025, 11, 6, 1, 0, 0);
        Assert.IsTrue(incidencia.EstaActiva(antesDeMedianoche));
        Assert.IsTrue(incidencia.EstaActiva(despuesDeMedianoche));
        Assert.IsFalse(incidencia.EstaActiva(despuesDeFin));
    }

    [TestMethod]
    public void EstaActiva_FechaMuyAnterior_DeberiaRetornarFalse()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fechaInicio = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidencia = new Incidencia("Test", "Descripción", 60, fechaInicio, atraccionIdEsperado);
        var fechaMuyAnterior = new DateTime(2020, 1, 1, 0, 0, 0);
        var resultado = incidencia.EstaActiva(fechaMuyAnterior);
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void EstaActiva_FechaMuyPosterior_DeberiaRetornarFalse()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fechaInicio = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidencia = new Incidencia("Test", "Descripción", 60, fechaInicio, atraccionIdEsperado);
        var fechaMuyPosterior = new DateTime(2030, 12, 31, 23, 59, 0);
        var resultado = incidencia.EstaActiva(fechaMuyPosterior);
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void EstaActiva_DuracionGrande_DeberiaFuncionarCorrectamente()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fechaInicio = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidencia = new Incidencia("Test", "Descripción", 10080, fechaInicio, atraccionIdEsperado);
        var enMedio = new DateTime(2025, 11, 8, 10, 0, 0);
        var alFinal = new DateTime(2025, 11, 12, 10, 0, 0);
        Assert.IsTrue(incidencia.EstaActiva(enMedio));
        Assert.IsFalse(incidencia.EstaActiva(alFinal));
    }

    [TestMethod]
    public void ObtenerFechaHoraFin_CalcularFechaFin_DeberiaRetornarFechaInicioMasDuracion()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fechaInicio = new DateTime(2025, 11, 5, 10, 30, 0);
        var duracionMinutos = 151;
        var incidencia = new Incidencia("Test", "Descripción", duracionMinutos, fechaInicio, atraccionIdEsperado);
        var fechaFinEsperada = new DateTime(2025, 11, 5, 13, 1, 0);
        var fechaFinObtenida = incidencia.ObtenerFechaHoraFin();
        Assert.AreEqual(fechaFinEsperada, fechaFinObtenida);
    }

    [TestMethod]
    public void AtraccionId_AsignarGuidValido_DeberiaAsignarCorrectamente()
    {
        var incidencia = new Incidencia();
        var atraccionIdEsperado = Guid.NewGuid();
        incidencia.AtraccionId = atraccionIdEsperado;
        Assert.AreEqual(atraccionIdEsperado, incidencia.AtraccionId);
    }

    [TestMethod]
    public void AtraccionId_ConstructorConParametros_DeberiaAsignarCorrectamente()
    {
        var atraccionIdEsperado = Guid.NewGuid();
        var fechaInicio = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidencia = new Incidencia("Test", "Descripción", 60, fechaInicio, atraccionIdEsperado);
        Assert.AreEqual(atraccionIdEsperado, incidencia.AtraccionId);
    }

    [TestMethod]
    public void AtraccionId_AsignarGuidEmpty_DeberiaAsignarCorrectamente()
    {
        var incidencia = new Incidencia();
        var atraccionIdVacio = Guid.Empty;
        incidencia.AtraccionId = atraccionIdVacio;
        Assert.AreEqual(Guid.Empty, incidencia.AtraccionId);
    }
}
