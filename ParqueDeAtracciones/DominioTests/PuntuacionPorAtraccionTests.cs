using Dominio;

namespace DominioTests;

[TestClass]
public class PuntuacionPorAtraccionTests
{
    private int _aforoActual;
    private Atraccion? _atraccion;
    private int _cantidadIncidencias;
    private int _capacidadMaxima;
    private string? _descripcion;
    private int _edadMinima;
    private string? _nombreAtraccion;
    private string? _tipoAtraccion;
    private Usuario? _usuario;

    [TestInitialize]
    public void Inicializar()
    {
        _nombreAtraccion = "Salton en el End";
        _tipoAtraccion = "MontañaRusa";
        _edadMinima = 18;
        _capacidadMaxima = 15;
        _aforoActual = 5;
        _descripcion = "Montaña rusa de minecraft";
        _cantidadIncidencias = 0;

        _atraccion = new Atraccion(_nombreAtraccion, _tipoAtraccion, _edadMinima, _aforoActual, _capacidadMaxima,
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
        Assert.AreEqual(estrat1.CalcularPuntuacion(_atraccion!, _usuario!), estrat2.CalcularPuntuacion(_atraccion!, _usuario!));
    }
}
