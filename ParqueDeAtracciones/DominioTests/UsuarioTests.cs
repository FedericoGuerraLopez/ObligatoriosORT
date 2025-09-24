using System.Net.Http.Headers;
using Dominio;

namespace DominioTests;

[TestClass]
public class UsuarioTests
{
    [TestMethod]
    public void CuandoSeLlamaConstructorDeAtraccion_CreaUnaAtraccionCorrectamente()
    {
        var nfc = Guid.NewGuid();
        var nombre = "Lamine";
        var apellido = "Yabien";
        var contrasena = "Contra!77";
        var correo = "correoultragod@gmail.comn";
        var result = new Usuario(nfc, nombre, apellido, contrasena, correo);
        Assert.IsNotNull(result);
        Assert.AreEqual(nombre, result.Nombre);
        Assert.AreEqual(apellido, result.Apellido);
        Assert.AreEqual(contrasena, result.Contrasena);
        Assert.AreEqual(correo, result.Correo);
        Assert.AreEqual(nfc, result.nfc);
    }
}
