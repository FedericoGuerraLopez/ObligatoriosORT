using Dominio;

namespace DominioTests;

[TestClass]
public class PuntuacionPorEventoTests
{
    private int _aforoActual;
    private Atraccion? _atraccionEnEvento;
    private Atraccion? _atraccionFueraDeEvento;
    private int _cantidadIncidencias;
    private int _capacidadMaxima;
    private string? _descripcion;
    private int _edadMinima;
    private EventoTematico? _eventoHoy;
    private EventoTematico? _eventoOtroDia;
    private DateTime _hoy;
    private string? _nombreAtraccion;
    private Ticket? _ticketEventoHoy;
    private Ticket? _ticketEventoOtroDia;
    private Ticket? _ticketGeneral;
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
        _hoy = DateTime.Today;

        _eventoHoy = new EventoTematico("Halloween Terror", _hoy, 100, 500);
        _atraccionEnEvento = new Atraccion("Cucarachas", "Espectaculo", 12, 15, 50, "Terror extremo", 0);
        _eventoHoy.AgregarAtraccion(_atraccionEnEvento);

        _eventoOtroDia = new EventoTematico(
            "Navidad Mágica",
            _hoy.AddDays(30),
            150,
            300);

        var atraccionEvento2 = new Atraccion(
            "Goku vs Alien X en persona",
            "Simulador",
            5,
            10,
            25,
            "Esta el omnitrix te juro",
            0);
        _eventoOtroDia.AgregarAtraccion(atraccionEvento2);

        _atraccionFueraDeEvento = new Atraccion(_nombreAtraccion, _tipoMontana, _edadMinima, _aforoActual,
            _capacidadMaxima, _descripcion, _cantidadIncidencias);

        _ticketGeneral = new Ticket("General", _hoy, null);
        _ticketEventoHoy = new Ticket("Evento Especial", _hoy, _eventoHoy);
        _ticketEventoOtroDia = new Ticket("Evento Especial", _hoy.AddDays(30), _eventoOtroDia);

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

        estr.CorrespondeBonificacion(null!, _atraccionFueraDeEvento!);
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
        var result = estr.CorrespondeBonificacion(_usuario!, _atraccionFueraDeEvento!);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CorrespondeBonificacion_UsuarioConSoloTicketGeneral_RetornaFalse()
    {
        _usuario!.AgregarTicket(_ticketGeneral);
        var estrategia = new PuntuacionPorEvento();
        var resultado = estrategia.CorrespondeBonificacion(_usuario!, _atraccionEnEvento!);

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void CorrespondeBonificacion_TicketEventoHoyConAtraccionDelEvento_RetornaTrue()
    {
        _usuario!.AgregarTicket(_ticketEventoHoy);
        var estrategia = new PuntuacionPorEvento();
        var resultado = estrategia.CorrespondeBonificacion(_usuario!, _atraccionEnEvento!);

        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void CorrespondeBonificacion_TicketEventoHoyConAtraccionFueraDelEvento_RetornaFalse()
    {
        _usuario!.AgregarTicket(_ticketEventoHoy);
        var estrategia = new PuntuacionPorEvento();
        var resultado = estrategia.CorrespondeBonificacion(_usuario!, _atraccionFueraDeEvento!);

        Assert.IsFalse(resultado, "La atracción no está en el evento");
    }

    [TestMethod]
    public void CorrespondeBonificacion_TicketEventoOtroDia_RetornaFalse()
    {
        _usuario!.AgregarTicket(_ticketEventoOtroDia);
        var estrategia = new PuntuacionPorEvento();
        var resultado = estrategia.CorrespondeBonificacion(_usuario!, _atraccionEnEvento!);

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void CorrespondeBonificacion_TicketGeneralYEventoHoy_RetornaTrue()
    {
        _usuario!.AgregarTicket(_ticketGeneral);
        _usuario!.AgregarTicket(_ticketEventoHoy);
        var estrategia = new PuntuacionPorEvento();
        var resultado = estrategia.CorrespondeBonificacion(_usuario!, _atraccionEnEvento!);

        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void CorrespondeBonificacion_VariosTicketsEventoSoloUnoEsHoy_RetornaTrue()
    {
        _usuario!.AgregarTicket(_ticketEventoOtroDia);
        _usuario!.AgregarTicket(_ticketEventoHoy);
        var estrategia = new PuntuacionPorEvento();
        var resultado = estrategia.CorrespondeBonificacion(_usuario!, _atraccionEnEvento!);

        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void CorrespondeBonificacion_VariosTicketsEventoPeroNingunoEsHoy_RetornaFalse()
    {
        _usuario!.AgregarTicket(_ticketEventoOtroDia);
        var otroTicket = new Ticket("Evento Especial", _hoy.AddDays(-10), _eventoOtroDia);
        _usuario!.AgregarTicket(otroTicket);

        var estrategia = new PuntuacionPorEvento();
        var resultado = estrategia.CorrespondeBonificacion(_usuario!, _atraccionEnEvento!);

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void CalcularPuntuacion_UsuarioSinTickets_Retorna0()
    {
        var estrategia = new PuntuacionPorEvento();

        var puntos = estrategia.CalcularPuntuacion(_atraccionEnEvento!, _usuario!);

        Assert.AreEqual(0, puntos);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CalcularPuntuacion_UsuarioNull_LanzaExcepcion()
    {
        var estrategia = new PuntuacionPorEvento();
        estrategia.CalcularPuntuacion(_atraccionEnEvento!, null!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void CalcularPuntuacion_AtraccionNull_LanzaExcepcion()
    {
        var estrategia = new PuntuacionPorEvento();
        estrategia.CalcularPuntuacion(null!, _usuario!);
    }

    [TestMethod]
    public void CalcularPuntuacion_CorrespondeBonificacionTrue_RetornaPuntosBasePorMultiplicador()
    {
        _usuario!.AgregarTicket(_ticketEventoHoy);
        var estrategia = new PuntuacionPorEvento();

        var puntos = estrategia.CalcularPuntuacion(_atraccionEnEvento!, _usuario!);

        Assert.AreEqual(100, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_NoCorrespondeBonificacionTrue_RetornaPuntosBase()
    {
        var estrategia = new PuntuacionPorEvento();

        var puntos = estrategia.CalcularPuntuacion(_atraccionEnEvento!, _usuario!);

        Assert.AreEqual(50, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_ConValoresPersonalizadosCorrespondeBonificacionTrue_RetornaValorCorrecto()
    {
        _usuario!.AgregarTicket(_ticketEventoHoy);
        var estrategia = new PuntuacionPorEvento(2, 100);

        var puntos = estrategia.CalcularPuntuacion(_atraccionEnEvento!, _usuario!);

        Assert.AreEqual(200, puntos);
    }

    [TestMethod]
    public void CalcularPuntuacion_ConValoresPersonalizadosNoCorrespondeBonificacionTrue_RetornaValorCorrecto()
    {
        _usuario!.AgregarTicket(_ticketEventoHoy);
        var estrategia = new PuntuacionPorEvento(2, 100);

        var puntos = estrategia.CalcularPuntuacion(_atraccionEnEvento!, _usuario!);

        Assert.AreEqual(2, puntos);
    }
}
