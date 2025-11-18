using Modelos.Response;

namespace ModelTests.ResponseTests;
[TestClass]
public class SaldoResponseTest
{
    [TestMethod]
    public void ConstructorVacio_CreaSaldoResponseCorrectamente()
    {
        var response = new SaldoResponse();

        Assert.AreEqual(Guid.Empty, response.UsuarioId);
        Assert.AreEqual(0, response.Total);
        Assert.IsInstanceOfType<SaldoResponse>(response);
    }

    [TestMethod]
    public void Setters_PermiteModificarPropiedades()
    {
        var response = new SaldoResponse();

        var nuevoUsuarioId = Guid.NewGuid();
        var nuevoTotal = 150;

        response.UsuarioId = nuevoUsuarioId;
        response.Total = nuevoTotal;

        Assert.AreEqual(nuevoUsuarioId, response.UsuarioId);
        Assert.AreEqual(nuevoTotal, response.Total);
    }
}
