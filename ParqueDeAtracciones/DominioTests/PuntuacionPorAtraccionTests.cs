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
        _tipoAtraccion = "Montaña Rusa";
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
    public void Ctor_Default_NoLanzaExcepcion_Y_SeteaNombre()
    {
        var estr = new PuntucionPorAtraccion();

        Assert.IsNotNull(estr);
        Assert.AreEqual("PorAtraccion", estr.Nombre);
    }
}
