using Dominio;
using EstrategiaPorAtraccion;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DominioTests;

[TestClass]
public class PuntuacionHoraTests
{
    private Atraccion? _atraccion;
    private Usuario? _usuario;

    [TestInitialize]
    public void Inicializar()
    {
        _atraccion = new Atraccion("Test", "Montaña rusa", 18, 5, 15, "Test");
        _usuario = new Usuario();
    }

    [TestMethod]
    public void CtorVacio_CreaPuntuacionHoraYSetteaNombre()
    {
        var estrategia = new PuntuacionHora();

        Assert.IsNotNull(estrategia);
        Assert.AreEqual("PorHora", estrategia.Nombre);
    }

    [TestMethod]
    public void CalcularPuntuacion_DentroDelRangoHorario_RetornaPuntosMultiplicados()
    {
        var estrategia = new PuntuacionHora();
        var fechaDentroRango = new DateTime(2025, 11, 17, 15, 30, 0);
        estrategia.ConfigurarProveedorFecha(() => fechaDentroRango);

        var puntos = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreEqual(1000, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_FueraDelRangoHorario_RetornaPuntosBase()
    {
        var estrategia = new PuntuacionHora();
        var fechaFueraRango = new DateTime(2025, 11, 17, 21, 0, 0);
        estrategia.ConfigurarProveedorFecha(() => fechaFueraRango);

        var puntos = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreEqual(500, puntos);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CalcularPuntuacion_AtraccionEsNull_TiraExcepcion()
    {
        var estrategia = new PuntuacionHora();
        estrategia.CalcularPuntuacion(null!, _usuario!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CalcularPuntuacion_UsuarioEsNull_TiraExcepcion()
    {
        var estrategia = new PuntuacionHora();
        estrategia.CalcularPuntuacion(_atraccion!, null!);
    }
}
