using Dominio;

namespace DominioTests;

[TestClass]
public class UsuarioTests
{
    [TestMethod]
    public void CuandoSeLlamaConstructorDeAtraccion_CreaUnaAtraccionCorrectamente()
    {
        var nombre = "Lamine";
        var apellido = "Yabien";
        var contrasena = "Contra!77";
        var correo = "correoultragod@gmail.comn";
        var result = new Usuario(nombre, apellido, correo, contrasena);
        Assert.IsNotNull(result);
        Assert.AreEqual(nombre, result.Nombre);
        Assert.AreEqual(apellido, result.Apellido);
        Assert.AreEqual(contrasena, result.Contrasena);
        Assert.AreEqual(correo, result.Correo);
    }

    [TestMethod]
    public void CuandoSeLlamaAlConstructorVacio_CreaUnaAtraccionCorrectamente()
    {
        var result = new Usuario();
        Assert.IsInstanceOfType(result, typeof(Usuario));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void SetNombre_CuandoElNombreEsNull_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Nombre = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetNombre_CuandoElNombreEsVacio_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Nombre = string.Empty;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetNombre_CuandoElNombreTieneMenosDe3Caracteres_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Nombre = "Wa";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetNombre_CuandoElNombreTieneMasDe10Caracteres_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Nombre = "tengoMuchosCaracteres";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetNombre_CuandoElNombreContieneEspacio_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Nombre = "wa wa wa";
    }

    [TestMethod]
    public void SetNombre_CuandoElNombreEsValido_SeCambiaCorrectamente()
    {
        var atraccion = new Usuario();
        var nombre = "Gonzalo";
        atraccion.Nombre = nombre;
        Assert.AreEqual(nombre, atraccion.Nombre);
    }

    [TestMethod]
    public void SetApellido_CuandoElApellidoEsValido_SeCambiaCorrectamente()
    {
        var atraccion = new Usuario();
        var apellido = "Kakaroto";
        atraccion.Apellido = apellido;
        Assert.AreEqual(apellido, atraccion.Apellido);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void SetApellido_CuandoElApellidoEsNull_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Apellido = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetApellido_CuandoElApellidoEsVacio_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Apellido = string.Empty;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetApellido_CuandoElApellidoTieneMenosDe3Caracteres_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Apellido = "Wa";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetApellido_CuandoElApellidoTieneMasDe15Caracteres_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Apellido = "tengoMuchosCaracteres";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetApellido_CuandoElApellidoContieneEspacio_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Apellido = "wa wa wa";
    }

    [TestMethod]
    public void SetCorreo_CuandoElCorreoEsValido_SeCambiaCorrectamente()
    {
        var atraccion = new Usuario();
        var correo = "correoperfecto@gmail.com";
        atraccion.Correo = correo;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void SetCorreo_CuandoElCorreoEsNull_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Correo = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetCorreo_CuandoElCorreoEsVacio_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Correo = string.Empty;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetCorreo_CuandoElCorreoNoContieneArrobaOPunto_TiraExcepcion()
    {
        var atraccion = new Usuario();
        var mailSinArrobaNiPunto = "mailsinarrobanipuntocom";
        atraccion.Correo = mailSinArrobaNiPunto;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetCorreo_CuandoElCorreoTieneMenosDe6Caracteres_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Correo = "@.com";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetCorreo_CuandoElCorreoTieneMasDe35Caracteres_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Correo = "tengodemasiadosdemasiadosdemasiadoscaracteres@gmail.com";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetCorreo_CuandoElCorreoContieneEspacio_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Correo = "correo con espacio@gmail.com";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void SetContrasena_CuandoContrasenaEsNull_TiraExcepcion()
    {
        var atraccion = new Usuario();
        atraccion.Contrasena = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetContrasena_LaContrasenaDebeTenerAlMenos8Digitos_EnOtroCasoTiraExcepcion()
    {
        var atraccion = new Usuario();
        var contrasena = "wa1!";
        atraccion.Contrasena = contrasena;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetContrasena_LaContrasenaDebeTenerMenosDe18Digitos_EnOtroCasoTiraExcepcion()
    {
        var atraccion = new Usuario();
        var contrasena = "contrasena1!MuyLarga";
        atraccion.Contrasena = contrasena;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetContrsena_LaConstrasenaNoTieneMayusuculas_EntoncesTiraExcepcion()
    {
        var atraccion = new Usuario();
        var contrasena = "contrsena1!";
        atraccion.Contrasena = contrasena;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetContrsena_LaConstrasenaNoTieneMinusculas_EntoncesTiraExcepcion()
    {
        var atraccion = new Usuario();
        var contrasena = "CONTRASENA1!";
        atraccion.Contrasena = contrasena;
    }
}
