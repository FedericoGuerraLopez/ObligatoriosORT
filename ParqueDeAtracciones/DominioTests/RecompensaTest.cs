using Dominio;

namespace DominioTests;
[TestClass]
public class RecompensaTest
{
    [TestMethod]
    public void NuevaRecompensa_CuandoConstructorVacio_EntoncesSeCrea()
    {
        var r = new Recompensa();
        Assert.IsNotNull(r);
    }

    [TestMethod]
    public void Recompensa_NombreValido_AsignaCorrectamente()
    {
        var r = new Recompensa();
        var esperado = "FastPass";
        r.Nombre = esperado;
        Assert.AreEqual(esperado, r.Nombre);
    }

    [TestMethod]
    public void Recompensa_DescripcionValida_AsignaCorrectamente()
    {
        var r = new Recompensa();
        var esperado = "Acceso prioritario a la atracción";
        r.Descripcion = esperado;
        Assert.AreEqual(esperado, r.Descripcion);
    }

    [TestMethod]
    public void Recompensa_CostoPuntosValido_AsignaCorrectamente()
    {
        var r = new Recompensa();
        var costo = 150;
        r.CostoPuntos = costo;
        Assert.AreEqual(costo, r.CostoPuntos);
    }

    [TestMethod]
    public void Recompensa_CantidadDisponibleValida_AsignaCorrectamente()
    {
        var r = new Recompensa();
        var cant = 7;
        r.CantidadDisponible = cant;
        Assert.AreEqual(cant, r.CantidadDisponible);
    }

    [TestMethod]
    public void Recompensa_NivelMembresiaNull_EsValido()
    {
        var r = new Recompensa();
        r.NivelMembresiaRequerido = null;
        Assert.IsNull(r.NivelMembresiaRequerido);
    }

    [TestMethod]
    public void Recompensa_NivelMembresiaValido_AsignaCorrectamente()
    {
        var r = new Recompensa();
        var nivel = "Estandar";
        r.NivelMembresiaRequerido = nivel;
        Assert.AreEqual(nivel, r.NivelMembresiaRequerido);
    }

    [TestMethod]
    public void Recompensa_ConstructorConParametros_AsignaCorrectamente()
    {
        var nombre = "Combo Snacks";
        var costo = 80;
        var stock = 12;
        var desc = "Pop + Nachos";
        var nivel = "Premium";

        var r = new Recompensa(nombre, costo, stock, desc, nivel);

        Assert.AreEqual(nombre, r.Nombre);
        Assert.AreEqual(costo, r.CostoPuntos);
        Assert.AreEqual(stock, r.CantidadDisponible);
        Assert.AreEqual(desc, r.Descripcion);
        Assert.AreEqual(nivel, r.NivelMembresiaRequerido);
    }

    [TestMethod]
    public void Recompensa_IdGeneradoNoEsVacio()
    {
        var r = new Recompensa("X", 10, 1, "Y", null);
        Assert.AreNotEqual(Guid.Empty, r.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Recompensa_NombreNulo_LanzaExcepcion()
    {
        var r = new Recompensa();
        r.Nombre = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Recompensa_DescripcionNula_LanzaExcepcion()
    {
        var r = new Recompensa();
        r.Descripcion = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Recompensa_CostoPuntosMenorOIgualACero_LanzaExcepcion()
    {
        var r = new Recompensa();
        r.CostoPuntos = 0;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Recompensa_CantidadDisponibleNegativa_LanzaExcepcion()
    {
        var r = new Recompensa();
        r.CantidadDisponible = -1;
    }
}
