using Dominio;

namespace DominioTests;

[TestClass]
public class PuntuacionPorAtraccionTests
{
    private int _aforoActual;
    private Atraccion? _atraccionEspectaculo;
    private Atraccion? _atraccionMontaña;
    private Atraccion? _atraccionSimulador;
    private Atraccion? _atraccionTipoIncorrecto;
    private Atraccion? _atraccionZonaInteractiva;
    private int _cantidadIncidencias;
    private int _capacidadMaxima;
    private string? _descripcion;
    private int _edadMinima;
    private string? _nombreAtraccion;
    private string? _tipoEsp;
    private string? _tipoIncorrecto;
    private string? _tipoMontana;
    private string? _tipoSim;
    private string? _tipoZonaInt;
    private Usuario? _usuario;

    [TestInitialize]
    public void Inicializar()
    {
        _nombreAtraccion = "Salton en el End";
        _tipoMontana = "Montaña Rusa";
        _tipoSim = "Simulador";
        _tipoEsp = "Espectaculo";
        _tipoZonaInt = "Zona interactiva";
        _tipoIncorrecto = "Parkour";
        _edadMinima = 18;
        _capacidadMaxima = 15;
        _aforoActual = 5;
        _descripcion = "Montaña rusa de minecraft";
        _cantidadIncidencias = 0;

        _atraccionMontaña = new Atraccion(_nombreAtraccion, _tipoMontana, _edadMinima, _aforoActual, _capacidadMaxima,
            _descripcion, _cantidadIncidencias);
        _atraccionSimulador = new Atraccion(_nombreAtraccion, _tipoSim, _edadMinima, _aforoActual, _capacidadMaxima,
            _descripcion, _cantidadIncidencias);
        _atraccionEspectaculo = new Atraccion(_nombreAtraccion, _tipoEsp, _edadMinima, _aforoActual, _capacidadMaxima,
            _descripcion, _cantidadIncidencias);
        _atraccionZonaInteractiva = new Atraccion(_nombreAtraccion, _tipoZonaInt, _edadMinima, _aforoActual,
            _capacidadMaxima,
            _descripcion, _cantidadIncidencias);
        _atraccionTipoIncorrecto = new Atraccion(_nombreAtraccion, _tipoIncorrecto, _edadMinima, _aforoActual,
            _capacidadMaxima,
            _descripcion, _cantidadIncidencias);

        _usuario = new Usuario();
    }

    [TestMethod]
    public void CtorVacio_CreaPuntuacionPorAtraccionYSetteaNombre()
    {
        var estr = new PuntuacionPorAtraccion();

        Assert.IsNotNull(estr);
        Assert.AreEqual("PorAtraccion", estr.Nombre);
    }

    [TestMethod]
    public void CalcularPuntuacion_DiferentesInstancias_RetornanMismoResultado()
    {
        var estrat1 = new PuntuacionPorAtraccion();
        var estrat2 = new PuntuacionPorAtraccion();

        Assert.AreNotSame(estrat1, estrat2);
        Assert.AreEqual(estrat1.CalcularPuntuacion(_atraccionMontaña!, _usuario!),
            estrat2.CalcularPuntuacion(_atraccionMontaña!, _usuario!));
    }

    [TestMethod]
    public void CalcularPuntuacion_VisitarMontañaRusa_Retorna100Puntos()
    {
        var estrategia = new PuntuacionPorAtraccion();
        var puntos = estrategia.CalcularPuntuacion(_atraccionMontaña!, _usuario!);

        Assert.AreEqual(100, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_VisitarSimulador_Retorna80Puntos()
    {
        var estrategia = new PuntuacionPorAtraccion();
        var puntos = estrategia.CalcularPuntuacion(_atraccionSimulador!, _usuario!);

        Assert.AreEqual(80, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_VisitarEspectaculo_Retorna60Puntos()
    {
        var estrategia = new PuntuacionPorAtraccion();
        var puntos = estrategia.CalcularPuntuacion(_atraccionEspectaculo!, _usuario!);

        Assert.AreEqual(60, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_VisitarZonaInteractiva_Retorna40Puntos()
    {
        var estrategia = new PuntuacionPorAtraccion();
        var puntos = estrategia.CalcularPuntuacion(_atraccionZonaInteractiva!, _usuario!);

        Assert.AreEqual(40, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_VisitarAtraccionDeOtroTipo_Retorna0Puntos()
    {
        var estrategia = new PuntuacionPorAtraccion();
        var puntos = estrategia.CalcularPuntuacion(_atraccionTipoIncorrecto!, _usuario!);

        Assert.AreEqual(0, puntos);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CalcularPuntuacion_AtraccionEsNull_TiraExcepcion()
    {
        var estrategia = new PuntuacionPorAtraccion();
        estrategia.CalcularPuntuacion(null!, _usuario!);
    }
}
