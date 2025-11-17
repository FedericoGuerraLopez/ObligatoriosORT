using Dominio;
using EstrategiaPorAtraccion;

namespace TestPuntuacionHora;

[TestClass]
public class TestsPuntuacionHora
{
    private int _aforoActual;
    private Atraccion? _atraccion;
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
        _tipoMontana = "Montaña rusa";
        _edadMinima = 18;
        _capacidadMaxima = 15;
        _aforoActual = 5;
        _descripcion = "Montaña rusa de minecraft";

        _atraccion = new Atraccion(
            _nombreAtraccion,
            _tipoMontana,
            _edadMinima,
            _aforoActual,
            _capacidadMaxima,
            _descripcion);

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
    public void CtorVacio_CreaPuntuacionHoraConValoresPorDefecto()
    {
        var estrategia = new PuntuacionHora();
        Assert.AreEqual(11, estrategia.HoraInicio);
        Assert.AreEqual(20, estrategia.HoraFin);
        Assert.AreEqual(500, estrategia.PuntosBase);
        Assert.AreEqual(2.0, estrategia.Multiplicador);
    }

    [TestMethod]
    public void CtorVacio_GeneraIdUnico()
    {
        var estrategia = new PuntuacionHora();
        Assert.AreNotEqual(Guid.Empty, estrategia.Id);
    }

    [TestMethod]
    public void CalcularPuntuacion_DiferentesInstancias_RetornanMismoResultado()
    {
        var estrat1 = new PuntuacionHora();
        var estrat2 = new PuntuacionHora();

        var fechaFija = new DateTime(2025, 11, 17, 15, 30, 0);
        estrat1.ConfigurarProveedorFecha(() => fechaFija);
        estrat2.ConfigurarProveedorFecha(() => fechaFija);

        var puntos1 = estrat1.CalcularPuntuacion(_atraccion!, _usuario!);
        var puntos2 = estrat2.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreNotSame(estrat1, estrat2);
        Assert.AreEqual(puntos1, puntos2);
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
    public void CalcularPuntuacion_EnHoraInicio_RetornaPuntosMultiplicados()
    {
        var estrategia = new PuntuacionHora();
        var fechaHoraInicio = new DateTime(2025, 11, 17, 11, 0, 0);
        estrategia.ConfigurarProveedorFecha(() => fechaHoraInicio);

        var puntos = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreEqual(1000, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_EnHoraFin_RetornaPuntosBase()
    {
        var estrategia = new PuntuacionHora();
        var fechaHoraFin = new DateTime(2025, 11, 17, 20, 0, 0);
        estrategia.ConfigurarProveedorFecha(() => fechaHoraFin);

        var puntos = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreEqual(500, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_UnMinutoAntesFin_RetornaPuntosMultiplicados()
    {
        var estrategia = new PuntuacionHora();
        var fechaCasiFin = new DateTime(2025, 11, 17, 19, 59, 0);
        estrategia.ConfigurarProveedorFecha(() => fechaCasiFin);

        var puntos = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreEqual(1000, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_MuyTemprano_RetornaPuntosBase()
    {
        var estrategia = new PuntuacionHora();
        var fechaTemprano = new DateTime(2025, 11, 17, 6, 0, 0);
        estrategia.ConfigurarProveedorFecha(() => fechaTemprano);

        var puntos = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreEqual(500, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_MuyTarde_RetornaPuntosBase()
    {
        var estrategia = new PuntuacionHora();
        var fechaTarde = new DateTime(2025, 11, 17, 23, 30, 0);
        estrategia.ConfigurarProveedorFecha(() => fechaTarde);

        var puntos = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreEqual(500, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_ConConfiguracionPersonalizada_UsaNuevosValores()
    {
        var estrategia = new PuntuacionHora
        {
            HoraInicio = 18,
            HoraFin = 21,
            PuntosBase = 100,
            Multiplicador = 3.0
        };

        var fechaDentroNuevoRango = new DateTime(2025, 11, 17, 19, 0, 0);
        estrategia.ConfigurarProveedorFecha(() => fechaDentroNuevoRango);

        var puntos = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreEqual(300, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_FueraDeRangoPersonalizado_RetornaNuevosPuntosBase()
    {
        var estrategia = new PuntuacionHora
        {
            HoraInicio = 18,
            HoraFin = 21,
            PuntosBase = 100,
            Multiplicador = 3.0
        };

        var fechaFueraRango = new DateTime(2025, 11, 17, 15, 0, 0);
        estrategia.ConfigurarProveedorFecha(() => fechaFueraRango);

        var puntos = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreEqual(100, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_MultiplicadorDecimal_RedondeaCorrectamente()
    {
        var estrategia = new PuntuacionHora
        {
            PuntosBase = 100,
            Multiplicador = 1.5
        };

        var fechaDentroRango = new DateTime(2025, 11, 17, 15, 0, 0);
        estrategia.ConfigurarProveedorFecha(() => fechaDentroRango);

        var puntos = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreEqual(150, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_MultiplicadorConDecimales_RedondeaCorrectamente()
    {
        var estrategia = new PuntuacionHora
        {
            PuntosBase = 33,
            Multiplicador = 3.3
        };

        var fechaDentroRango = new DateTime(2025, 11, 17, 15, 0, 0);
        estrategia.ConfigurarProveedorFecha(() => fechaDentroRango);

        var puntos = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreEqual(109, puntos);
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

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CalcularPuntuacion_AmbosNull_TiraExcepcion()
    {
        var estrategia = new PuntuacionHora();
        estrategia.CalcularPuntuacion(null!, null!);
    }

    [TestMethod]
    public void CalcularPuntuacion_DiferentesFechasMismoDia_UsaSoloHora()
    {
        var estrategia = new PuntuacionHora();

        var fecha1 = new DateTime(2025, 1, 1, 15, 0, 0);
        var fecha2 = new DateTime(2025, 12, 31, 15, 0, 0);

        estrategia.ConfigurarProveedorFecha(() => fecha1);
        var puntos1 = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        estrategia.ConfigurarProveedorFecha(() => fecha2);
        var puntos2 = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreEqual(puntos1, puntos2);
        Assert.AreEqual(1000, puntos1);
    }

    [TestMethod]
    public void CalcularPuntuacion_SinConfigurarProveedorFecha_UsaDateTimeNow()
    {
        var estrategia = new PuntuacionHora();
        var puntos = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.IsTrue(puntos > 0);
        Assert.IsTrue(puntos == 500 || puntos == 1000);
    }

    [TestMethod]
    public void CalcularPuntuacion_VariasLlamadasMismoDia_RetornaResultadosConsistentes()
    {
        var estrategia = new PuntuacionHora();
        var fechaFija = new DateTime(2025, 11, 17, 15, 30, 0);
        estrategia.ConfigurarProveedorFecha(() => fechaFija);

        var puntos1 = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);
        var puntos2 = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);
        var puntos3 = estrategia.CalcularPuntuacion(_atraccion!, _usuario!);

        Assert.AreEqual(puntos1, puntos2);
        Assert.AreEqual(puntos2, puntos3);
        Assert.AreEqual(1000, puntos1);
    }
}
