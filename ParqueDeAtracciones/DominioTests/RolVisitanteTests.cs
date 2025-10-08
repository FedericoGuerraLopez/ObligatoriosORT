using Dominio;

namespace DominioTests;

[TestClass]
public class RolVisitanteTests
{
    [TestMethod]
    public void ConstructorVacio_CreaVisitanteCorrectamente()
    {
        var visitante = new RolVisitante();
        Assert.IsInstanceOfType(visitante, typeof(RolVisitante));
    }

    [TestMethod]
    public void ConstructorVacio_CreaVisitanteConLosDatosHeredadosDelRol()
    {
        var visitante = new RolVisitante();
        Assert.AreEqual("RolVisitante", visitante.Nombre);
        Assert.AreNotEqual(Guid.Empty, visitante.Id);
    }

    [TestMethod]
    public void ConstructorNoVacio_CreaVisitanteCorrectamente()
    {
        DateTime fechaNacimiento = DateTime.Now - TimeSpan.FromDays(100);
        var nivelDeMembresia = "VIP";
        var visitante = new RolVisitante(fechaNacimiento, nivelDeMembresia);
        Assert.IsInstanceOfType(visitante, typeof(RolVisitante));
    }

    [TestMethod]
    public void ConstructorNoVacio_CreaVisitanteConLosDatosHeredadosDelRol()
    {
        DateTime fechaNacimiento = DateTime.Now - TimeSpan.FromDays(100);
        var nivelDeMembresia = "VIP";
        var visitante = new RolVisitante(fechaNacimiento, nivelDeMembresia);
        Assert.AreEqual("RolVisitante", visitante.Nombre);
        Assert.AreNotEqual(Guid.Empty, visitante.Id);
    }

    [TestMethod]
    public void ConstructorNoVacio_CreaVisitanteConLosDatosAsignadosCorrectamente()
    {
        DateTime fechaNacimiento = DateTime.Now - TimeSpan.FromDays(100);
        var nivelDeMembresia = "VIP";
        var visitante = new RolVisitante(fechaNacimiento, nivelDeMembresia);
        Assert.AreEqual("RolVisitante", visitante.Nombre);
        Assert.AreEqual(fechaNacimiento, visitante.FechaNacimiento);
        Assert.AreEqual(nivelDeMembresia, visitante.NivelMembresia);
        Assert.AreNotEqual(Guid.Empty, visitante.Id);
    }

    [TestMethod]
    public void ConstructorNoVacio_CreaVisitanteConPuntuacionEnCero()
    {
        DateTime fechaNacimiento = DateTime.Now - TimeSpan.FromDays(100);
        var nivelDeMembresia = "VIP";
        var visitante = new RolVisitante(fechaNacimiento, nivelDeMembresia);

        Assert.AreEqual(0, visitante.Puntuacion);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetFechaNacimiento_LaFechaEsMayorOIgualAHoy_TiraExcepcion()
    {
        var visitante = new RolVisitante();
        visitante.FechaNacimiento = DateTime.Today;
    }

    [TestMethod]
    public void SetFechaNacimiento_CuandoLaFechaEsValida_ActualizaCorrectamente()
    {
        var visitante = new RolVisitante();
        DateTime fechaNacimiento = DateTime.Now - TimeSpan.FromDays(10);
        visitante.FechaNacimiento = fechaNacimiento;

        Assert.AreEqual(fechaNacimiento, visitante.FechaNacimiento);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetNivelMembresia_CuandoLaMembresiaNoEsUnaDeLasOpciones_TiraExcepcion()
    {
        var visitante = new RolVisitante();
        visitante.NivelMembresia = "Gojo podria ganarle a Goku";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void SetNivelMembresia_CuandoLaMembresiaNull_TiraExcepcion()
    {
        var visitante = new RolVisitante();
        visitante.NivelMembresia = null!;
    }

    [TestMethod]
    public void SetNivelMembresia_CuandoLaMembresiaEsUnaDeLasOpciones_SeActualizaCorrectamente()
    {
        var visitante1 = new RolVisitante();
        var visitante2 = new RolVisitante();
        var visitante3 = new RolVisitante();
        var membresiaVIP = "VIP";
        var membresiaPremium = "Premium";
        var membresiaEstandar = "Estándar";
        visitante1.NivelMembresia = membresiaVIP;
        visitante2.NivelMembresia = membresiaPremium;
        visitante3.NivelMembresia = membresiaEstandar;

        Assert.AreEqual(membresiaVIP, visitante1.NivelMembresia);
        Assert.AreEqual(membresiaPremium, visitante2.NivelMembresia);
        Assert.AreEqual(membresiaEstandar, visitante3.NivelMembresia);
    }

    [TestMethod]
    public void SetPuntuacion_CuandoLosDatosSonCorrectos_SeCambiaCorrectamente()
    {
        var visitante = new RolVisitante();
        var puntuacion = 20;

        visitante.Puntuacion = puntuacion;

        Assert.AreEqual(puntuacion, visitante.Puntuacion);
    }
}
