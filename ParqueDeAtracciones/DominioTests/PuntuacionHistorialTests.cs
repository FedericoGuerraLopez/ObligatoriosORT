using Dominio;

namespace DominioTests;

[TestClass]
public class PuntuacionHistorialTests
{
    [TestMethod]
    public void NuevoPuntuacionHistorial_CuandoConstructorVacio_EntoncesSeCrea()
    {
        var p = new PuntuacionHistorial();
        Assert.IsNotNull(p);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void PuntuacionHistorial_CuandoUsuarioIdEsVacio_LanzaExcepcion()
    {
        var p = new PuntuacionHistorial();
        p.UsuarioId = Guid.Empty;
    }

    [TestMethod]
    public void PuntuacionHistorial_CuandoUsuarioIdEsValido_AsignaCorrectamente()
    {
        var p = new PuntuacionHistorial();
        var id = Guid.NewGuid();
        p.UsuarioId = id;
        Assert.AreEqual(id, p.UsuarioId);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void PuntuacionHistorial_CuandoFechaEsPorDefecto_LanzaExcepcion()
    {
        var p = new PuntuacionHistorial();
        p.FechaHora = default;
    }

    [TestMethod]
    public void PuntuacionHistorial_CuandoFechaEsValida_AsignaCorrectamente()
    {
        var p = new PuntuacionHistorial();
        var fecha = new DateTime(2025, 10, 28, 12, 0, 0);
        p.FechaHora = fecha;
        Assert.AreEqual(fecha, p.FechaHora);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void PuntuacionHistorial_CuandoOrigenEsNulo_LanzaExcepcion()
    {
        var p = new PuntuacionHistorial();
        p.Origen = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void PuntuacionHistorial_CuandoOrigenEsVacio_LanzaExcepcion()
    {
        var p = new PuntuacionHistorial();
        p.Origen = string.Empty;
    }

    [TestMethod]
    public void PuntuacionHistorial_CuandoOrigenEsValido_AsignaCorrectamente()
    {
        var p = new PuntuacionHistorial();
        var origen = "Visita";
        p.Origen = origen;
        Assert.AreEqual(origen, p.Origen);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void PuntuacionHistorial_CuandoDetalleEsNulo_LanzaExcepcion()
    {
        var p = new PuntuacionHistorial();
        p.Detalle = null!;
    }

    [TestMethod]
    public void PuntuacionHistorial_CuandoDetalleValido_AsignaCorrectamente()
    {
        var p = new PuntuacionHistorial();
        var detalle = "Montaña Rusa";
        p.Detalle = detalle;
        Assert.AreEqual(detalle, p.Detalle);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void PuntuacionHistorial_CuandoPuntosSonCero_LanzaExcepcion()
    {
        var p = new PuntuacionHistorial();
        p.Puntos = 0;
    }

    [TestMethod]
    public void PuntuacionHistorial_CuandoPuntosSonPositivos_AsignaCorrectamente()
    {
        var p = new PuntuacionHistorial();
        p.Puntos = 50;
        Assert.AreEqual(50, p.Puntos);
    }

    [TestMethod]
    public void PuntuacionHistorial_CuandoPuntosSonNegativos_AsignaCorrectamente()
    {
        var p = new PuntuacionHistorial();
        p.Puntos = -20; // válido para canje
        Assert.AreEqual(-20, p.Puntos);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void PuntuacionHistorial_CuandoEstrategiaNombreEsNulo_LanzaExcepcion()
    {
        var p = new PuntuacionHistorial();
        p.EstrategiaNombre = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void PuntuacionHistorial_CuandoEstrategiaNombreEsVacio_LanzaExcepcion()
    {
        var p = new PuntuacionHistorial();
        p.EstrategiaNombre = string.Empty;
    }

    [TestMethod]
    public void PuntuacionHistorial_CuandoEstrategiaNombreValido_AsignaCorrectamente()
    {
        var p = new PuntuacionHistorial();
        var nombre = "PorAtraccion";
        p.EstrategiaNombre = nombre;
        Assert.AreEqual(nombre, p.EstrategiaNombre);
    }

    [TestMethod]
    public void PuntuacionHistorial_CuandoConstructorConParametros_AsignaCorrectamente()
    {
        var usuarioId = Guid.NewGuid();
        var fecha = new DateTime(2025, 10, 28, 14, 0, 0);
        var origen = "Canje";
        var detalle = "FastPass";
        var puntos = -100;
        var estrategia = "N/A";

        var p = new PuntuacionHistorial(usuarioId, fecha, origen, detalle, puntos, estrategia);

        Assert.AreEqual(usuarioId, p.UsuarioId);
        Assert.AreEqual(fecha, p.FechaHora);
        Assert.AreEqual(origen, p.Origen);
        Assert.AreEqual(detalle, p.Detalle);
        Assert.AreEqual(puntos, p.Puntos);
        Assert.AreEqual(estrategia, p.EstrategiaNombre);
    }
}
