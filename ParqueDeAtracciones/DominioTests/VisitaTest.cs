using Dominio;

namespace DominioTests;

[TestClass]
public class VisitaTest
{
    [TestMethod]
    public void NuevaVisita_CuandoConstructorPorDefecto_EntoncesEsCreada()
    {
        var visita = new Visita();
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    public void NuevaVisita_CuandoConstructorPorDefecto_EntoncesGeneraId()
    {
        var visita = new Visita();
        Assert.AreNotEqual(Guid.Empty, visita.Id);
    }

    [TestMethod]
    public void NuevaVisita_CuandoConstructorPorDefecto_EntoncesSeteaValoresPorDefectoValidos()
    {
        var visita = new Visita();
        Assert.AreNotEqual(Guid.Empty, visita.UsuarioId);
        Assert.AreNotEqual(Guid.Empty, visita.AtraccionId);
    }

    [TestMethod]
    public void NuevaVisita_CuandoConstructorPorDefecto_EntoncesFechaVisitaEsReciente()
    {
        DateTime antes = DateTime.UtcNow.AddSeconds(-5);
        var visita = new Visita();
        DateTime despues = DateTime.UtcNow.AddSeconds(5);

        Assert.IsTrue(visita.FechaVisita >= antes && visita.FechaVisita <= despues);
    }

    [TestMethod]
    public void NuevaVisita_CuandoConstructorPorDefecto_PuntuacionSeInicializaEn0()
    {
        var visita = new Visita();

        Assert.AreEqual(0, visita.Puntuacion);
    }

    [TestMethod]
    public void NuevaVisita_CuandoConstructorRecibeParametros_EntoncesAsignaCorrectamente()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var fecha = new DateTime(2025, 10, 03, 12, 00, 00, DateTimeKind.Utc);

        var visita = new Visita(usuarioId, atraccionId, fecha);

        Assert.AreNotEqual(Guid.Empty, visita.Id);
        Assert.AreEqual(usuarioId, visita.UsuarioId);
        Assert.AreEqual(atraccionId, visita.AtraccionId);
        Assert.AreEqual(fecha, visita.FechaVisita);
        Assert.AreEqual(0, visita.Puntuacion);
    }

    [TestMethod]
    public void NuevaVisita_CuandoSeAsignaUsuarioId_EntoncesSeAsignaCorrectamente()
    {
        var visita = new Visita();
        var esperado = Guid.NewGuid();

        visita.UsuarioId = esperado;

        Assert.AreEqual(esperado, visita.UsuarioId);
    }

    [TestMethod]
    public void NuevaVisita_CuandoSeAsignaAtraccionId_EntoncesSeAsignaCorrectamente()
    {
        var visita = new Visita();
        var esperado = Guid.NewGuid();

        visita.AtraccionId = esperado;

        Assert.AreEqual(esperado, visita.AtraccionId);
    }

    [TestMethod]
    public void NuevaVisita_CuandoSeAsignaFechaVisita_EntoncesSeAsignaCorrectamente()
    {
        var visita = new Visita();
        var esperado = new DateTime(2025, 09, 02, 14, 45, 00, DateTimeKind.Utc);

        visita.FechaVisita = esperado;

        Assert.AreEqual(esperado, visita.FechaVisita);
    }

    [TestMethod]
    public void NuevaVisita_CuandoSeAsignaId_EntoncesSeAsignaCorrectamente()
    {
        var visita = new Visita();
        var nuevoId = Guid.NewGuid();

        visita.Id = nuevoId;

        Assert.AreEqual(nuevoId, visita.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaVisita_CuandoUsuarioIdEsVacio_EntoncesLanzaExcepcion()
    {
        var visita = new Visita();
        visita.UsuarioId = Guid.Empty;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaVisita_CuandoSetterIdEsGuidVacio_EntoncesLanzaExcepcion()
    {
        var visita = new Visita();
        visita.Id = Guid.Empty;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NuevaVisita_CuandoSetterAtraccionIdEsGuidVacio_EntoncesLanzaExcepcion()
    {
        var visita = new Visita();
        visita.AtraccionId = Guid.Empty;
    }

    [TestMethod]
    public void SetPuntuacion_CuandoLosDatosSonCorrectos_SeCambiaCorrectamente()
    {
        var visita = new Visita();
        var puntuacion = 20;

        visita.Puntuacion = puntuacion;

        Assert.AreEqual(puntuacion, visita.Puntuacion);
    }

    [TestMethod]
    public void MarcarSalida_CuandoNoFueMarcadaAntes_EntoncesCambiaSalioATrue()
    {
        var visita = new Visita();
        visita.MarcarSalida();
        Assert.IsTrue(visita.Salio, "La propiedad Salio debe quedar en true luego de marcar salida.");
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void MarcarSalida_CuandoYaFueMarcadaAntes_EntoncesLanzaInvalidOperationException()
    {
        var visita = new Visita();
        visita.MarcarSalida();
        visita.MarcarSalida();
    }
}
