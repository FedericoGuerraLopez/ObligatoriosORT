using Dominio;

namespace DominioTests;

[TestClass]
public class PuntuacionPorEventoTests
{
    private Atraccion? _atraccion;
    private int _aforoActual;
    private int _cantidadIncidencias;
    private int _capacidadMaxima;
    private string? _descripcion;
    private int _edadMinima;
    private string? _nombreAtraccion;
    private string? _tipoMontana;
    private Usuario? _usuario;

    [TestInitialize]
    public void Inicializar()
    {
        _nombreAtraccion = "Salton en el End";
        _tipoMontana = "Montaña Rusa";
        _edadMinima = 18;
        _capacidadMaxima = 15;
        _aforoActual = 5;
        _descripcion = "Montaña rusa de minecraft";
        _cantidadIncidencias = 0;

        _atraccion = new Atraccion(_nombreAtraccion, _tipoMontana, _edadMinima, _aforoActual, _capacidadMaxima,
            _descripcion, _cantidadIncidencias);

        _usuario = new Usuario();
    }

    [TestMethod]
    public void CtorVacio_CreaPuntuacionPorEventoYSetteaDatos()
    {
        var puntosBase = 50;
        var multiplicador = 2.0;
        var estr = new PuntuacionPorEvento();

        Assert.IsNotNull(estr);
        Assert.AreEqual("PorEvento", estr.Nombre);
        Assert.AreEqual(puntosBase, estr.PuntosBase);
        Assert.AreEqual(multiplicador, estr.Multiplicador);
    }

    [TestMethod]
    public void CtorNoVacios_CreaPuntuacionPorEventoYSetteaDatos()
    {
        var puntosBase = 100;
        var multiplicador = 2.5;
        var estr = new PuntuacionPorEvento(puntosBase, multiplicador);

        Assert.IsNotNull(estr);
        Assert.AreEqual("PorEvento", estr.Nombre);
        Assert.AreEqual(puntosBase, estr.PuntosBase);
        Assert.AreEqual(multiplicador, estr.Multiplicador);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CorrespondeBonificacion_CuandoUsuarioEsNull_TiraExcepcion()
    {
        var estr = new PuntuacionPorEvento();

        estr.CorrespondeBonificacion(null!, _atraccion!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CorrespondeBonificacion_CuandoAtraccionEsNull_TiraExcepcion()
    {
        var estr = new PuntuacionPorEvento();

        estr.CorrespondeBonificacion(_usuario!, null!);
    }

    [TestMethod]
    public void CorrespondeBonificacion_CuandoUsuarioNoTienTickets_RetornaFalse()
    {
        var estr = new PuntuacionPorEvento();
        var result = estr.CorrespondeBonificacion(_usuario!, _atraccion!);

        Assert.IsFalse(result);
    }
}
