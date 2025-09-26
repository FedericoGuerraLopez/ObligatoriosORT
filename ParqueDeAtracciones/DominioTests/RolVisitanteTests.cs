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
        var fechaNacimiento = DateTime.Now - TimeSpan.FromDays(100);
        var nivelDeMembresia = "VIP";
        var visitante = new RolVisitante(fechaNacimiento,nivelDeMembresia);
        Assert.IsInstanceOfType(visitante, typeof(RolVisitante));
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
        var fechaNacimiento = DateTime.Now - TimeSpan.FromDays(10);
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
}
