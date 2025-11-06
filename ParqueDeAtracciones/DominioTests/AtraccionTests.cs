using Dominio;

namespace DominioTests;

[TestClass]
public class AtraccionTests
{
    [TestMethod]
    public void NuevaAtraccion_CuandoConstructorNoEsNulo_EntoncesEsCreado()
    {
        var atraccion = new Atraccion();
        Assert.IsNotNull(atraccion);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevaAtraccion_CuandoNombreEsNulo_EntoncesLanzaExcepcion()
    {
        var atraccion = new Atraccion();
        atraccion.Nombre = null!;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoNombreEsValido_EntoncesSeAsignaCorrectamente()
    {
        var atraccion = new Atraccion();
        var nombreEsperado = "KekeAlmeida";
        atraccion.Nombre = "KekeAlmeida";
        Assert.AreEqual(atraccion.Nombre, nombreEsperado);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoEdadMinimaEsMenorOIgualACero_EntoncesLanzaExcepcion()
    {
        var atraccion = new Atraccion();
        atraccion.EdadMinima = 0;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoEdadMinimaEsUnValorValido_EntoncesSeAsignaCorrectamente()
    {
        var atraccion = new Atraccion();
        var edadEsperada = 76;
        atraccion.EdadMinima = edadEsperada;
        Assert.AreEqual(atraccion.EdadMinima, edadEsperada);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoEdadMinimaEsMayorACien_EntoncesLanzaExcepcion()
    {
        var atraccion = new Atraccion();
        var edadEsperada = 101;
        atraccion.EdadMinima = edadEsperada;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoCapacidadMaximaEsMenorAUno_EntoncesLanzaExcepcion()
    {
        var atraccion = new Atraccion();
        atraccion.CapacidadMaxima = 0;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoCapacidadMaximaEsUnValorValido_EntoncesSeAsignaCorrectamente()
    {
        var atraccion = new Atraccion();
        var capacidadMaximaEsperada = 99;
        atraccion.CapacidadMaxima = capacidadMaximaEsperada;
        Assert.AreEqual(atraccion.CapacidadMaxima, capacidadMaximaEsperada);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevaAtraccion_CuandoDescripcionEsNula_EntoncesLanzaExcepcion()
    {
        var atraccion = new Atraccion();
        atraccion.Descripcion = null!;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoDescripcionNoEsNula_EntoncesSeAsignaCorrectamente()
    {
        var atraccion = new Atraccion();
        var descripcionEsperada = "CopaLibertadores";
        atraccion.Descripcion = descripcionEsperada;
        Assert.AreEqual(atraccion.Descripcion, descripcionEsperada);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevaAtraccion_CuandoElTipoEsNulo_EntoncesLanzaExcepcion()
    {
        var atraccion = new Atraccion();
        atraccion.Tipo = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoElTipoNoEsUnaDeLasOpcionesValidas_EntoncesLanzaExcepcion()
    {
        var atraccion = new Atraccion();
        var tipoAAsignar = "bmw";
        atraccion.Tipo = tipoAAsignar;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoElTipoEsUnaDeLasOpcionesValidas_EntoncesAsignaCorrectamente()
    {
        var atraccion = new Atraccion();
        var tipoEsperado = "Montaña rusa";
        atraccion.Tipo = tipoEsperado;
        Assert.AreEqual(atraccion.Tipo, tipoEsperado);
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoConstructorRecibeParametros_EntoncesCreaYAsignaCorrectamente()
    {
        var nombreAtraccion = "Gusanito loco";
        var tipoAtraccion = "Montaña rusa";
        var edadMinimaAtraccion = 8;
        var capacidadMaximaAtraccion = 16;
        var descripcionAtraccion = "La mejor atraccion del pais";
        var cantidadIncidenciasAtraccion = 0;
        var atraccion = new Atraccion(nombreAtraccion, tipoAtraccion, edadMinimaAtraccion, 11, capacidadMaximaAtraccion,
            descripcionAtraccion, cantidadIncidenciasAtraccion);
        Assert.AreEqual(nombreAtraccion, atraccion.Nombre);
        Assert.AreEqual(tipoAtraccion, atraccion.Tipo);
        Assert.AreEqual(edadMinimaAtraccion, atraccion.EdadMinima);
        Assert.AreEqual(capacidadMaximaAtraccion, atraccion.CapacidadMaxima);
        Assert.AreEqual(descripcionAtraccion, atraccion.Descripcion);
        Assert.AreEqual(cantidadIncidenciasAtraccion, atraccion.CantidadIncidencias);
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoSeAsignaId_EntoncesSeAsignaCorrectamente()
    {
        var atraccion = new Atraccion("Superman", "Montaña rusa", 18, 22, 30, "Velocidad extrema", 0);
        Assert.AreNotEqual(Guid.Empty, atraccion.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoSeAsignaAforoActualMenorACero_EntoncesLanzaExcepcion()
    {
        var atraccion = new Atraccion();
        atraccion.AforoActual = -1;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoSeAsignaAforoActualMayorACapacidadMaxima_EntoncesLanzaExcepcion()
    {
        var atraccion = new Atraccion();
        var cantMaxima = 10;
        var aforo = 11;
        atraccion.CapacidadMaxima = cantMaxima;
        atraccion.AforoActual = aforo;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoSeAsignaAforoActualValorValido_EntoncesSeAsignaCorrectamente()
    {
        var atraccion = new Atraccion();
        var aforo = 11;
        atraccion.AforoActual = aforo;
        Assert.AreEqual(aforo, atraccion.AforoActual);
    }

    [TestMethod]
    public void Atraccion_CuandoLeAgregoUnaIncidencia_EntoncesSeAsignaCorrectamente()
    {
        var atraccion = new Atraccion();
        var incidencia = new Incidencia();
        atraccion.AgregarIncidencia(incidencia);
        Assert.AreEqual(1, atraccion.Incidencias.Count);
    }

    [TestMethod]
    public void TieneIncidenciaActiva_CuandoHayIncidenciaActiva_EntoncesRetornaTrue()
    {
        var atraccion = new Atraccion();
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 30, 0);
        var incidenciaActiva = new Incidencia("Mantenimiento", "Revisión de seguridad", 60,
            new DateTime(2025, 11, 5, 10, 0, 0), atraccion.Id);
        atraccion.AgregarIncidencia(incidenciaActiva);
        var resultado = atraccion.TieneIncidenciaActiva(fechaHoraActual);
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void TieneIncidenciaActiva_CuandoNoHayIncidenciasActivas_EntoncesRetornaFalse()
    {
        var atraccion = new Atraccion();
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidenciaInactiva = new Incidencia("Mantenimiento", "Revisión de seguridad", 60,
            new DateTime(2025, 11, 4, 10, 0, 0), atraccion.Id);
        atraccion.AgregarIncidencia(incidenciaInactiva);
        var resultado = atraccion.TieneIncidenciaActiva(fechaHoraActual);
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void TieneIncidenciaActiva_CuandoNoHayIncidencias_EntoncesRetornaFalse()
    {
        var atraccion = new Atraccion();
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 0, 0);
        var resultado = atraccion.TieneIncidenciaActiva(fechaHoraActual);
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void ObtenerIncidenciasActivas_CuandoHayVariasActivas_EntoncesRetornaTodasLasActivas()
    {
        var atraccion = new Atraccion();
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 30, 0);
        var incidenciaActiva1 = new Incidencia("Mantenimiento 1", "Revisión de seguridad", 60,
            new DateTime(2025, 11, 5, 10, 0, 0), atraccion.Id);
        var incidenciaActiva2 = new Incidencia("Mantenimiento 2", "Revisión eléctrica", 45,
            new DateTime(2025, 11, 5, 10, 15, 0), atraccion.Id);
        var incidenciaInactiva = new Incidencia("Mantenimiento 3", "Pasado", 60,
            new DateTime(2025, 11, 4, 10, 0, 0), atraccion.Id);
        atraccion.AgregarIncidencia(incidenciaActiva1);
        atraccion.AgregarIncidencia(incidenciaActiva2);
        atraccion.AgregarIncidencia(incidenciaInactiva);
        List<Incidencia> resultado = atraccion.ObtenerIncidenciasActivas(fechaHoraActual);
        Assert.AreEqual(2, resultado.Count);
        Assert.IsTrue(resultado.Contains(incidenciaActiva1));
        Assert.IsTrue(resultado.Contains(incidenciaActiva2));
        Assert.IsFalse(resultado.Contains(incidenciaInactiva));
    }

    [TestMethod]
    public void ObtenerIncidenciasActivas_CuandoNoHayActivas_EntoncesRetornaListaVacia()
    {
        var atraccion = new Atraccion();
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidenciaInactiva = new Incidencia("Mantenimiento", "Pasado", 60,
            new DateTime(2025, 11, 4, 10, 0, 0), atraccion.Id);
        atraccion.AgregarIncidencia(incidenciaInactiva);
        List<Incidencia> resultado = atraccion.ObtenerIncidenciasActivas(fechaHoraActual);
        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public void Constructor_CuandoSeInvoca_EntoncesInicializaIncidenciasComoListaVacia()
    {
        var atraccion = new Atraccion();
        Assert.IsNotNull(atraccion.Incidencias);
        Assert.AreEqual(0, atraccion.Incidencias.Count);
    }

    [TestMethod]
    public void ConstructorConParametros_CuandoSeInvoca_EntoncesInicializaIncidenciasComoListaVacia()
    {
        var atraccion = new Atraccion("Test", "Montaña rusa", 12, 0, 20,
            "Descripción", []);
        Assert.IsNotNull(atraccion.Incidencias);
        Assert.AreEqual(0, atraccion.Incidencias.Count);
    }
}
