using Dominio;

namespace DominioTests;

[TestClass]
public class PuntuacionPorComboTest
{
    private int _aforoActual;
    private Atraccion? _atraccion1;
    private Atraccion? _atraccion2;
    private Atraccion? _atraccion3;
    private Atraccion? _atraccion4;
    private List<Atraccion>? _atraccionesCombo;
    private int _cantidadIncidencias;
    private int _capacidadMaxima;
    private string? _descripcion;
    private int _edadMinima;
    private string? _nombreAtraccion1;
    private string? _nombreAtraccion2;
    private string? _nombreAtraccion3;
    private string? _nombreAtraccion4;
    private RolVisitante? _rolVisitante;
    private string? _tipoAtraccion1;
    private string? _tipoAtraccion2;
    private string? _tipoAtraccion3;
    private string? _tipoAtraccion4;
    private Usuario? _usuario;
    private Usuario? _usuarioNoVisitante;

    [TestInitialize]
    public void Inicializar()
    {
        _nombreAtraccion1 = "Salton en el End";
        _nombreAtraccion2 = "Montarse en un ghast";
        _nombreAtraccion3 = "Matar al ender dragon";
        _nombreAtraccion4 = "Picar ancient debris";
        _tipoAtraccion1 = "Montaña rusa";
        _tipoAtraccion2 = "Simulador";
        _tipoAtraccion3 = "Zona interactiva";
        _tipoAtraccion4 = "Simulador";
        _edadMinima = 18;
        _capacidadMaxima = 15;
        _aforoActual = 5;
        _descripcion = "cosa epica de minecraft";
        _cantidadIncidencias = 0;

        _usuario = new Usuario("Juan", "Perez", "juan@gmail.com", "Password123!");
        _rolVisitante = new RolVisitante(DateTime.Now.AddYears(-20), "Estándar");
        _usuario.AgregarRol(_rolVisitante);

        _usuarioNoVisitante = new Usuario();

        _atraccion1 = new Atraccion(_nombreAtraccion1, _tipoAtraccion1, _edadMinima, _aforoActual, _capacidadMaxima,
            _descripcion, _cantidadIncidencias);
        _atraccion2 = new Atraccion(_nombreAtraccion2, _tipoAtraccion2, _edadMinima, _aforoActual, _capacidadMaxima,
            _descripcion, _cantidadIncidencias);
        _atraccion3 = new Atraccion(_nombreAtraccion3, _tipoAtraccion3, _edadMinima, _aforoActual, _capacidadMaxima,
            _descripcion, _cantidadIncidencias);
        _atraccion4 = new Atraccion(_nombreAtraccion4, _tipoAtraccion4, _edadMinima, _aforoActual, _capacidadMaxima,
            _descripcion, _cantidadIncidencias);

        _atraccionesCombo = [_atraccion1!, _atraccion2!, _atraccion3!];
    }

    [TestMethod]
    public void CtorVacio_CreaPuntuacionComboConValoresPorDefecto()
    {
        var estrategia = new PuntuacionPorCombo();

        Assert.IsNotNull(estrategia);
        Assert.AreEqual("PorCombo", estrategia.Nombre);
        Assert.AreEqual(15, estrategia.VentanaMinutos);
        Assert.AreEqual(120, estrategia.PuntosBonificacion);
        Assert.IsNotNull(estrategia.Atracciones);
        Assert.AreEqual(0, estrategia.Atracciones.Count);
    }

    [TestMethod]
    public void CtorConParametros_CreaPuntuacionComboCorrectamente()
    {
        var estrategia = new PuntuacionPorCombo(20, 150, _atraccionesCombo!);

        Assert.IsNotNull(estrategia);
        Assert.AreEqual("PorCombo", estrategia.Nombre);
        Assert.AreEqual(20, estrategia.PuntosBonificacion);
        Assert.AreEqual(150, estrategia.VentanaMinutos);
        if(estrategia.Atracciones != null)
        {
            Assert.AreEqual(3, estrategia.Atracciones.Count);
        }
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Ctor_VentanaMinutosCero_LanzaExcepcion()
    {
        _ = new PuntuacionPorCombo(10, 0, _atraccionesCombo!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Ctor_VentanaMinutosNegativa_LanzaExcepcion()
    {
        _ = new PuntuacionPorCombo(100, -5, _atraccionesCombo!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Ctor_AtraccionesNull_TiraExcepcion()
    {
        _ = new PuntuacionPorCombo(100);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Ctor_AtraccionesListaVacia_TiraExcepcion()
    {
        var atracciones = new List<Atraccion>();
        _ = new PuntuacionPorCombo(100, 15, atracciones);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Ctor_PuntosBonificacionNegativos_LanzaExcepcion()
    {
        _ = new PuntuacionPorCombo(-100, 5, _atraccionesCombo!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Ctor_PuntosBonificacionCero_LanzaExcepcion()
    {
        _ = new PuntuacionPorCombo(0, 5, _atraccionesCombo!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CalcularPuntuacion_UsuarioNull_LanzaExcepcion()
    {
        var estrategia = new PuntuacionPorCombo(100, 15, _atraccionesCombo!);
        estrategia.CalcularPuntuacion(null!, null!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CalcularPuntuacion_AtraccionNull_LanzaExcepcion()
    {
        var estrategia = new PuntuacionPorCombo(100, 15, _atraccionesCombo!);
        estrategia.CalcularPuntuacion(null!, _usuario!);
    }

    [TestMethod]
    public void CalcularPuntuacion_UsuarioSinVisitasPrevias_Retorna0()
    {
        var estrategia = new PuntuacionPorCombo(100, 15, _atraccionesCombo!);
        var puntos = estrategia.CalcularPuntuacion(_atraccion1!, _usuario!);

        Assert.AreEqual(0, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_AtraccionNoEstaEnCombo_Retorna0()
    {
        var estrategia = new PuntuacionPorCombo(100, 15, _atraccionesCombo!);
        DateTime ahora = DateTime.Now;

        _rolVisitante!.Visita!.Add(new Visita(_usuario!.Nfc, _atraccion1!.Id, ahora.AddMinutes(-10)));
        _rolVisitante!.Visita!.Add(new Visita(_usuario!.Nfc, _atraccion2!.Id, ahora.AddMinutes(-5)));

        var puntos = estrategia.CalcularPuntuacion(_atraccion4!, _usuario!);

        Assert.AreEqual(0, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_VisitasFueraDeLaVentanaDeTiempo_Retorna0()
    {
        var estrategia = new PuntuacionPorCombo(100, 15, _atraccionesCombo!);
        DateTime ahora = DateTime.Now;

        _rolVisitante!.Visita!.Add(new Visita(_usuario!.Nfc, _atraccion1!.Id, ahora.AddMinutes(-20)));
        _rolVisitante!.Visita!.Add(new Visita(_usuario!.Nfc, _atraccion2!.Id, ahora.AddMinutes(-18)));

        var puntos = estrategia.CalcularPuntuacion(_atraccion3!, _usuario!);

        Assert.AreEqual(0, puntos);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CalcularPuntuacion_ElUsuarioNoEsVisitante_TiraExcepcion()
    {
        var estrategia = new PuntuacionPorCombo(100, 15, _atraccionesCombo!);
        _ = estrategia.CalcularPuntuacion(_atraccion3!, _usuarioNoVisitante!);
    }

    [TestMethod]
    public void CalcularPuntuacion_ComboCompletoDentroDelTiempo_RetornaBonificacion()
    {
        var estrategia = new PuntuacionPorCombo(100, 15, _atraccionesCombo!);
        DateTime ahora = DateTime.Now;

        _rolVisitante!.Visita!.Add(new Visita(_usuario!.Nfc, _atraccion1!.Id, ahora.AddMinutes(-10)));
        _rolVisitante!.Visita!.Add(new Visita(_usuario!.Nfc, _atraccion2!.Id, ahora.AddMinutes(-5)));

        var puntos = estrategia.CalcularPuntuacion(_atraccion3!, _usuario!);

        Assert.AreEqual(100, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_UnaVisitaDentroYOtraFuera_Retorna0()
    {
        var estrategia = new PuntuacionPorCombo(100, 15, _atraccionesCombo!);
        DateTime ahora = DateTime.Now;

        _rolVisitante!.Visita!.Add(new Visita(_usuario!.Nfc, _atraccion1!.Id, ahora.AddMinutes(-10))); // Dentro
        _rolVisitante!.Visita!.Add(new Visita(_usuario!.Nfc, _atraccion2!.Id, ahora.AddMinutes(-20))); // Fuera

        var puntos = estrategia.CalcularPuntuacion(_atraccion3!, _usuario!);

        Assert.AreEqual(0, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_ComboEn2Atracciones_FuncionaCorrectamente()
    {
        var comboChico = new List<Atraccion> { _atraccion1!, _atraccion2! };
        var estrategia = new PuntuacionPorCombo(150, 20, comboChico);
        DateTime ahora = DateTime.Now;

        _rolVisitante!.Visita!.Add(new Visita(_usuario!.Nfc, _atraccion1!.Id, ahora.AddMinutes(-5)));

        var puntos = estrategia.CalcularPuntuacion(_atraccion2!, _usuario!);

        Assert.AreEqual(150, puntos);
    }
}
