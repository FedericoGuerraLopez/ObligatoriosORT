using Dominio;

namespace DominioTests;
[TestClass]
public class ReporteTest
{
     [TestMethod]
    public void NuevoReporte_CuandoConstructorNoEsNulo_EntoncesEsCreado()
    {
        var reporte = new Reporte();
        Assert.IsNotNull(reporte);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevoReporte_CuandoNombreEsNulo_EntoncesLanzaExcepcion()
    {
        var reporte = new Reporte();
        reporte.NombreAtraccion = null!;
    }

    [TestMethod]
    public void NuevoReporte_CuandoNombreEsValido_EntoncesSeAsignaCorrectamente()
    {
        var reporte = new Reporte();
        var nombreEsperado = "Montaña Rusa";
        reporte.NombreAtraccion = nombreEsperado;
        Assert.AreEqual(nombreEsperado, reporte.NombreAtraccion);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevoReporte_CuandoCantidadVisitasEsMenorACero_EntoncesLanzaExcepcion()
    {
        var reporte = new Reporte();
        reporte.CantidadVisitas = -1;
    }

    [TestMethod]
    public void NuevoReporte_CuandoCantidadVisitasEsValida_EntoncesSeAsignaCorrectamente()
    {
        var reporte = new Reporte();
        var esperada = 123;
        reporte.CantidadVisitas = esperada;
        Assert.AreEqual(esperada, reporte.CantidadVisitas);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevoReporte_CuandoAtraccionIdEsGuidEmpty_EntoncesLanzaExcepcion()
    {
        var reporte = new Reporte();
        
        reporte.AtraccionId = Guid.Empty;
    }

    [TestMethod]
    public void NuevoReporte_CuandoSeAsignaAtraccionIdValido_EntoncesSeAsignaCorrectamente()
    {
        var reporte = new Reporte();
        var idEsperado = Guid.NewGuid();
        reporte.AtraccionId = idEsperado;
        Assert.AreEqual(idEsperado, reporte.AtraccionId);
    }

    [TestMethod]
    public void NuevoReporte_CuandoConstructorRecibeParametros_EntoncesCreaYAsignaCorrectamente()
    {
        var id = Guid.NewGuid();
        var nombre = "Casa del Terror";
        var cantidad = 42;

        var reporte = new Reporte(id, nombre, cantidad);

        Assert.AreEqual(id, reporte.AtraccionId);
        Assert.AreEqual(nombre, reporte.NombreAtraccion);
        Assert.AreEqual(cantidad, reporte.CantidadVisitas);
    }
}
