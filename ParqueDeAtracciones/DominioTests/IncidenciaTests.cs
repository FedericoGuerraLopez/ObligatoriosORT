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
        throw new NotImplementedException();
    }
}
