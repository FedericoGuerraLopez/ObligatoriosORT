

using Dominio;

namespace DominioTests;

[TestClass]
public class EventosTematicosTest
{
    [TestMethod]
    public void NuevoEventoTematico_CuandoConstructorNoEsNulo_EntoncesEsCreado()
    {
        EventoTematico evento = new EventoTematico();
        Assert.IsNotNull(evento);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NuevoEventoTematico_CuandoNombreEsNulo_EntoncesLanzaExcepcion()
    {
        var evento= new EventoTematico();
        evento.Nombre = null!;
    }
}
