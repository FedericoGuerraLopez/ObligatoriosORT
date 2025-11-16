using Dominio;

namespace DominioTests;

[TestClass]
public class AtraccionTests
{
    private Atraccion _atraccionGenerica = null!;

    [TestInitialize]
    public void OnInitialize()
    {
        _atraccionGenerica = new Atraccion();
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoConstructorNoEsNulo_EntoncesEsCreado()
    {
        Assert.IsNotNull(_atraccionGenerica);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevaAtraccion_CuandoNombreEsNulo_EntoncesLanzaExcepcion()
    {
         _atraccionGenerica.Nombre = null!;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoNombreEsValido_EntoncesSeAsignaCorrectamente()
    {
        var nombreEsperado = "KekeAlmeida";

         _atraccionGenerica.Nombre = "KekeAlmeida";

        Assert.AreEqual(_atraccionGenerica.Nombre, nombreEsperado);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoEdadMinimaEsMenorOIgualACero_EntoncesLanzaExcepcion()
    {
         _atraccionGenerica.EdadMinima = 0;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoEdadMinimaEsUnValorValido_EntoncesSeAsignaCorrectamente()
    {
        var edadEsperada = 76;

         _atraccionGenerica.EdadMinima = edadEsperada;

        Assert.AreEqual(_atraccionGenerica.EdadMinima, edadEsperada);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoEdadMinimaEsMayorACien_EntoncesLanzaExcepcion()
    {
        var edadEsperada = 101;

         _atraccionGenerica.EdadMinima = edadEsperada;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoCapacidadMaximaEsMenorAUno_EntoncesLanzaExcepcion()
    {
         _atraccionGenerica.CapacidadMaxima = 0;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoCapacidadMaximaEsUnValorValido_EntoncesSeAsignaCorrectamente()
    {
        var capacidadMaximaEsperada = 99;

         _atraccionGenerica.CapacidadMaxima = capacidadMaximaEsperada;

        Assert.AreEqual(_atraccionGenerica.CapacidadMaxima, capacidadMaximaEsperada);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevaAtraccion_CuandoDescripcionEsNula_EntoncesLanzaExcepcion()
    {
         _atraccionGenerica.Descripcion = null!;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoDescripcionNoEsNula_EntoncesSeAsignaCorrectamente()
    {
        var descripcionEsperada = "CopaLibertadores";

         _atraccionGenerica.Descripcion = descripcionEsperada;

        Assert.AreEqual(_atraccionGenerica.Descripcion, descripcionEsperada);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevaAtraccion_CuandoElTipoEsNulo_EntoncesLanzaExcepcion()
    {
         _atraccionGenerica.Tipo = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoElTipoNoEsUnaDeLasOpcionesValidas_EntoncesLanzaExcepcion()
    {
        var tipoAAsignar = "bmw";

         _atraccionGenerica.Tipo = tipoAAsignar;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoElTipoEsUnaDeLasOpcionesValidas_EntoncesAsignaCorrectamente()
    {
        var tipoEsperado = "Montaña rusa";

         _atraccionGenerica.Tipo = tipoEsperado;

        Assert.AreEqual(_atraccionGenerica.Tipo, tipoEsperado);
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoConstructorRecibeParametros_EntoncesCreaYAsignaCorrectamente()
    {
        var nombreAtraccion = "Gusanito loco";
        var tipoAtraccion = "Montaña rusa";
        var edadMinimaAtraccion = 8;
        var capacidadMaximaAtraccion = 16;
        var descripcionAtraccion = "La mejor atraccion del pais";

        var atraccion = new Atraccion(nombreAtraccion, tipoAtraccion, edadMinimaAtraccion, 11, capacidadMaximaAtraccion,
            descripcionAtraccion);

        Assert.AreEqual(nombreAtraccion, atraccion.Nombre);
        Assert.AreEqual(tipoAtraccion, atraccion.Tipo);
        Assert.AreEqual(edadMinimaAtraccion, atraccion.EdadMinima);
        Assert.AreEqual(capacidadMaximaAtraccion, atraccion.CapacidadMaxima);
        Assert.AreEqual(descripcionAtraccion, atraccion.Descripcion);
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoSeAsignaId_EntoncesSeAsignaCorrectamente()
    {
        var atraccion = new Atraccion("Superman", "Montaña rusa", 18, 22, 30, "Velocidad extrema");

        Assert.AreNotEqual(Guid.Empty, atraccion.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoSeAsignaAforoActualMenorACero_EntoncesLanzaExcepcion()
    {
         _atraccionGenerica.AforoActual = -1;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoSeAsignaAforoActualMayorACapacidadMaxima_EntoncesLanzaExcepcion()
    {
        var cantMaxima = 10;
        var aforo = 11;
         _atraccionGenerica.CapacidadMaxima = cantMaxima;

         _atraccionGenerica.AforoActual = aforo;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoSeAsignaAforoActualValorValido_EntoncesSeAsignaCorrectamente()
    {
        var aforo = 11;

         _atraccionGenerica.AforoActual = aforo;

        Assert.AreEqual(aforo,  _atraccionGenerica.AforoActual);
    }

    [TestMethod]
    public void Atraccion_CuandoLeAgregoUnaIncidencia_EntoncesSeAsignaCorrectamente()
    {
        var incidencia = new Incidencia();

         _atraccionGenerica.AgregarIncidencia(incidencia);

        Assert.AreEqual(1,  _atraccionGenerica.Incidencias.Count);
    }

    [TestMethod]
    public void TieneIncidenciaActiva_CuandoHayIncidenciaActiva_EntoncesRetornaTrue()
    {
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 30, 0);
        var incidenciaActiva = new Incidencia("Mantenimiento", "Revisión de seguridad", 60,
            new DateTime(2025, 11, 5, 10, 0, 0),  _atraccionGenerica.Id);
         _atraccionGenerica.AgregarIncidencia(incidenciaActiva);

        var resultado = _atraccionGenerica.TieneIncidenciaActiva(fechaHoraActual);

        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void TieneIncidenciaActiva_CuandoNoHayIncidenciasActivas_EntoncesRetornaFalse()
    {
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidenciaInactiva = new Incidencia("Mantenimiento", "Revisión de seguridad", 60,
            new DateTime(2025, 11, 4, 10, 0, 0),  _atraccionGenerica.Id);
         _atraccionGenerica.AgregarIncidencia(incidenciaInactiva);

        var resultado = _atraccionGenerica.TieneIncidenciaActiva(fechaHoraActual);

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void TieneIncidenciaActiva_CuandoNoHayIncidencias_EntoncesRetornaFalse()
    {
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 0, 0);

        var resultado = _atraccionGenerica.TieneIncidenciaActiva(fechaHoraActual);

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void ObtenerIncidenciasActivas_CuandoHayVariasActivas_EntoncesRetornaTodasLasActivas()
    {
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 30, 0);
        var incidenciaActiva1 = new Incidencia("Mantenimiento 1", "Revisión de seguridad", 60,
            new DateTime(2025, 11, 5, 10, 0, 0),  _atraccionGenerica.Id);
        var incidenciaActiva2 = new Incidencia("Mantenimiento 2", "Revisión eléctrica", 45,
            new DateTime(2025, 11, 5, 10, 15, 0),  _atraccionGenerica.Id);
        var incidenciaInactiva = new Incidencia("Mantenimiento 3", "Pasado", 60,
            new DateTime(2025, 11, 4, 10, 0, 0),  _atraccionGenerica.Id);
         _atraccionGenerica.AgregarIncidencia(incidenciaActiva1);
         _atraccionGenerica.AgregarIncidencia(incidenciaActiva2);
         _atraccionGenerica.AgregarIncidencia(incidenciaInactiva);

        List<Incidencia> resultado = _atraccionGenerica.ObtenerIncidenciasActivas(fechaHoraActual);

        Assert.AreEqual(2, resultado.Count);
        Assert.IsTrue(resultado.Contains(incidenciaActiva1));
        Assert.IsTrue(resultado.Contains(incidenciaActiva2));
        Assert.IsFalse(resultado.Contains(incidenciaInactiva));
    }

    [TestMethod]
    public void ObtenerIncidenciasActivas_CuandoNoHayActivas_EntoncesRetornaListaVacia()
    {
        var fechaHoraActual = new DateTime(2025, 11, 5, 10, 0, 0);
        var incidenciaInactiva = new Incidencia("Mantenimiento", "Pasado", 60,
            new DateTime(2025, 11, 4, 10, 0, 0),  _atraccionGenerica.Id);
         _atraccionGenerica.AgregarIncidencia(incidenciaInactiva);

        List<Incidencia> resultado = _atraccionGenerica.ObtenerIncidenciasActivas(fechaHoraActual);

        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public void Constructor_CuandoSeInvoca_EntoncesInicializaIncidenciasComoListaVacia()
    {
        Assert.IsNotNull(_atraccionGenerica.Incidencias);
        Assert.AreEqual(0, _atraccionGenerica.Incidencias.Count);
    }

    [TestMethod]
    public void ConstructorConParametros_CuandoSeInvoca_EntoncesInicializaIncidenciasComoListaVacia()
    {
        var atraccion = new Atraccion("Test", "Montaña rusa", 12, 0, 20,
            "Descripción");

        Assert.IsNotNull(atraccion.Incidencias);
        Assert.AreEqual(0, atraccion.Incidencias.Count);
    }
}
