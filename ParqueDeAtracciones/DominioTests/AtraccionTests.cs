using Dominio;

namespace DominioTests;

[TestClass]
public class AtraccionTests
{
    [TestMethod]
    public void NuevaAtraccion_CuandoConstructorNoEsNulo_EntoncesEsCreado()
    {
        Atraccion atraccion = new Atraccion();
        Assert.IsNotNull(atraccion);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevaAtraccion_CuandoNombreEsNulo_EntoncesLanzaExcepcion()
    {
        Atraccion atraccion = new Atraccion();
        atraccion.Nombre = null!;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoNombreEsValido_EntoncesSeAsignaCorrectamente()
    {
        Atraccion atraccion = new Atraccion();
        var nombreEsperado = "KekeAlmeida";
        atraccion.Nombre = "KekeAlmeida";
        Assert.AreEqual(atraccion.Nombre, nombreEsperado);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoEdadMinimaEsMenorOIgualACero_EntoncesLanzaExcepcion()
    {
        Atraccion atraccion = new Atraccion();
        atraccion.EdadMinima = 0;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoEdadMinimaEsUnValorValido_EntoncesSeAsignaCorrectamente()
    {
        Atraccion atraccion = new Atraccion();
        var edadEsperada = 76;
        atraccion.EdadMinima = edadEsperada;
        Assert.AreEqual(atraccion.EdadMinima, edadEsperada);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoEdadMinimaEsMayorACien_EntoncesLanzaExcepcion()
    {
        Atraccion atraccion = new Atraccion();
        var edadEsperada = 101;
        atraccion.EdadMinima = edadEsperada;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoCapacidadMaximaEsMenorAUno_EntoncesLanzaExcepcion()
    {
        Atraccion atraccion = new Atraccion();
        atraccion.CapacidadMaxima = 0;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoCapacidadMaximaEsUnValorValido_EntoncesSeAsignaCorrectamente()
    {
        Atraccion atraccion = new Atraccion();
        var capacidadMaximaEsperada = 99;
        atraccion.CapacidadMaxima = capacidadMaximaEsperada;
        Assert.AreEqual(atraccion.CapacidadMaxima, capacidadMaximaEsperada);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevaAtraccion_CuandoDescripcionEsNula_EntoncesLanzaExcepcion()
    {
        Atraccion atraccion = new Atraccion();
        atraccion.Descripcion = null!;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoDescripcionNoEsNula_EntoncesSeAsignaCorrectamente()
    {
        Atraccion atraccion = new Atraccion();
        var descripcionEsperada = "CopaLibertadores";
        atraccion.Descripcion = descripcionEsperada;
        Assert.AreEqual(atraccion.Descripcion, descripcionEsperada);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoLaCantidadDeIncidenciasEsMenorACero_EntoncesLanzaExcepcion()
    {
        Atraccion atraccion = new Atraccion();
        atraccion.CantidadIncidencias = -1;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoLaCantidadDeIncidenciasEsMayorACero_EntoncesSeAsignaCorrectamente()
    {
        Atraccion atraccion = new Atraccion();
        var cantidadIncidenciasEsperada = 1899;
        atraccion.CantidadIncidencias = cantidadIncidenciasEsperada;
        Assert.AreEqual(atraccion.CantidadIncidencias, cantidadIncidenciasEsperada);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevaAtraccion_CuandoElTipoEsNulo_EntoncesLanzaExcepcion()
    {
        Atraccion atraccion = new Atraccion();
        atraccion.Tipo = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoElTipoNoEsUnaDeLasOpcionesValidas_EntoncesLanzaExcepcion()
    {
        Atraccion atraccion = new Atraccion();
        var tipoAAsignar = "bmw";
        atraccion.Tipo = tipoAAsignar;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoElTipoEsUnaDeLasOpcionesValidas_EntoncesAsignaCorrectamente()
    {
        Atraccion atraccion = new Atraccion();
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
        Atraccion atraccion = new Atraccion(nombreAtraccion, tipoAtraccion, edadMinimaAtraccion, 11, capacidadMaximaAtraccion, descripcionAtraccion, cantidadIncidenciasAtraccion);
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
        Atraccion atraccion = new Atraccion();
        atraccion.AforoActual = -1;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaAtraccion_CuandoSeAsignaAforoActualMayorACapacidadMaxima_EntoncesLanzaExcepcion()
    {
        Atraccion atraccion = new Atraccion();
        var cantMaxima = 10;
        var aforo = 11;
        atraccion.CapacidadMaxima = cantMaxima;
        atraccion.AforoActual = aforo;
    }

    [TestMethod]
    public void NuevaAtraccion_CuandoSeAsignaAforoActualValorValido_EntoncesSeAsignaCorrectamente()
    {
        Atraccion atraccion = new Atraccion();
        var aforo = 11;
        atraccion.AforoActual = aforo;
        Assert.AreEqual(aforo, atraccion.AforoActual);
    }
}
