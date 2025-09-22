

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
}
