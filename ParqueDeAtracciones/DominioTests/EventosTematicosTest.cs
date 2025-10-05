using Dominio;

namespace DominioTests;

[TestClass]
public class EventosTematicosTest
{
    [TestMethod]
    public void NuevoEventoTematico_CuandoConstructorNoEsNulo_EntoncesEsCreado()
    {
        var evento = new EventoTematico();
        Assert.IsNotNull(evento);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevoEventoTematico_CuandoNombreEsNulo_EntoncesLanzaExcepcion()
    {
        var evento = new EventoTematico();
        evento.Nombre = null;
    }

    [TestMethod]
    public void NuevoEventoTematico_CuandoNombreEsCorrecto_SeAsignaCorrectamente()
    {
        var evento = new EventoTematico();
        evento.Nombre = "evento A";
        Assert.AreEqual(evento.Nombre, "evento A");
    }

    [TestMethod]
    public void FechaHora_CumpleFormato_SeCreaCorrectamente()
    {
        var evento = new EventoTematico();
        evento.FechaHora = DateTime.Today;
        Assert.AreEqual(evento.FechaHora, DateTime.Today);
    }

    [TestMethod]
    public void AforoActual_Esvalido_SeAgrega_SeSeteaCorrectamente()
    {
        var evento = new EventoTematico();
        evento.Aforo = 5;
        Assert.AreEqual(evento.Aforo, 5);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Aforo_CuandoEsNegativo_LanzaExcepcion()
    {
        var evento = new EventoTematico();
        evento.Aforo = -5;
    }

    [TestMethod]
    public void CostoAdicional_Esvalido_SeSeteaCorrectamente()
    {
        var evento = new EventoTematico();
        evento.CostoAdicional = 200;
        Assert.AreEqual(evento.CostoAdicional, 200);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CostoAdicional_CuandoEsNegativo_LanzaExcepcion()
    {
        var evento = new EventoTematico();
        evento.CostoAdicional = -200;
    }

    [TestMethod]
    public void ListaDeAtraccion_CuandoSeAgregaAtraccion_SeAgregaCorrectamente()
    {
        var evento = new EventoTematico();
        var atraccion = new Atraccion();
        evento.AgregarAtraccion(atraccion);
        Assert.IsTrue(evento.Atracciones != null && evento.Atracciones.Contains(atraccion));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ListaDeAtraccion_AgregarCuandoEsNulo_LanzaExcepcion()
    {
        var evento = new EventoTematico();
        Atraccion? atraccion = null;
        evento.AgregarAtraccion(atraccion);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ListaDeAtraccion_AgregarDuplicado_LanzaExcepcion()
    {
        var evento = new EventoTematico();
        var atraccion = new Atraccion();
        evento.AgregarAtraccion(atraccion);
        evento.AgregarAtraccion(atraccion);
    }

    [TestMethod]
    public void ListaDeAtraccion_CuandoEsCreadoElEventoTematico_ListaVacia()
    {
        var evento = new EventoTematico("eventoEspecial", DateTime.Now, 5, 200);
        Assert.IsTrue(evento.ListaAtraccionesEsVacia());
    }

    [TestMethod]
    public void NuevoEventoTematico_SiConstructorNoEsNulo_EntoncesEsCreado()
    {
        var evento = new EventoTematico("eventoEspecial", DateTime.Now, 5, 200);
        Assert.IsNotNull(evento);
    }

    [TestMethod]
    public void Atracciones_SeteoListaCorrectamente()
    {
        var evento = new EventoTematico();
        var atracciones = new List<Atraccion>();
        evento.Atracciones = atracciones;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void FechaHora_FechaPorDefecto_LanzaExcepcion()
    {
        var evento = new EventoTematico();
        evento.FechaHora = default;
    }

    [TestMethod]
    public void EventoTematico_CuandoLlamoAReducirAforo_EntoncesElAforoSeReduce()
    {
        var evento = new EventoTematico();
        evento.ReducirAforo();
        Assert.IsTrue(evento.Aforo == 0);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void EventoTematico_CuandoLlamoAReducirAforoSiendoCeroElAforo_EntoncesLanzaExcepcion()
    {
        var evento = new EventoTematico();
        evento.Aforo = 0;
        evento.ReducirAforo();
    }
}
