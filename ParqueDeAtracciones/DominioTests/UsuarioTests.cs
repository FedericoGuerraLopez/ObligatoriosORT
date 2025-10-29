using Dominio;

namespace DominioTests;

[TestClass]
public class UsuarioTests
{
    [TestMethod]
    public void CuandoSeLlamaConstructorDeUsuario_CreaUnUsuarioCorrectamente()
    {
        var nombre = "Lamine";
        var apellido = "Yabien";
        var contrasena = "Contra!77";
        var correo = "correoultragod@gmail.comn";
        var usuario = new Usuario(nombre, apellido, correo, contrasena);
        Assert.IsNotNull(usuario);
        Assert.AreEqual(nombre, usuario.Nombre);
        Assert.AreEqual(apellido, usuario.Apellido);
        Assert.AreEqual(contrasena, usuario.Contrasena);
        Assert.AreEqual(correo, usuario.Correo);
    }

    [TestMethod]
    public void ConstructorNoVacio_ElUsuarioTieneUnaListaDeAtraccionesVacia()
    {
        var nombre = "Lamine";
        var apellido = "Yabien";
        var contrasena = "Contra!77";
        var correo = "correoultragod@gmail.comn";
        var usuario = new Usuario(nombre, apellido, correo, contrasena);
        Assert.AreEqual(0, usuario.Roles.Count);
    }

    [TestMethod]
    public void CuandoSeLlamaAlConstructorVacio_CreaUnausuarioCorrectamente()
    {
        var usuario = new Usuario();
        Assert.IsInstanceOfType(usuario, typeof(Usuario));
    }

    [TestMethod]
    public void ConstructorVacio_ElUsuarioTieneUnaListaDeAtraccionesVacia()
    {
        var usuario = new Usuario();
        Assert.AreEqual(0, usuario.Roles.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void SetNombre_CuandoElNombreEsNull_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Nombre = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetNombre_CuandoElNombreEsVacio_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Nombre = string.Empty;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetNombre_CuandoElNombreTieneMenosDe3Caracteres_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Nombre = "Wa";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetNombre_CuandoElNombreTieneMasDe10Caracteres_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Nombre = "tengoMuchosCaracteres";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetNombre_CuandoElNombreContieneEspacio_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Nombre = "wa wa wa";
    }

    [TestMethod]
    public void SetNombre_CuandoElNombreEsValido_SeCambiaCorrectamente()
    {
        var usuario = new Usuario();
        var nombre = "Gonzalo";
        usuario.Nombre = nombre;
        Assert.AreEqual(nombre, usuario.Nombre);
    }

    [TestMethod]
    public void SetApellido_CuandoElApellidoEsValido_SeCambiaCorrectamente()
    {
        var usuario = new Usuario();
        var apellido = "Kakaroto";
        usuario.Apellido = apellido;
        Assert.AreEqual(apellido, usuario.Apellido);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void SetApellido_CuandoElApellidoEsNull_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Apellido = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetApellido_CuandoElApellidoEsVacio_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Apellido = string.Empty;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetApellido_CuandoElApellidoTieneMenosDe3Caracteres_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Apellido = "Wa";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetApellido_CuandoElApellidoTieneMasDe15Caracteres_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Apellido = "tengoMuchosCaracteres";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetApellido_CuandoElApellidoContieneEspacio_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Apellido = "wa wa wa";
    }

    [TestMethod]
    public void SetCorreo_CuandoElCorreoEsValido_SeCambiaCorrectamente()
    {
        var usuario = new Usuario();
        var correo = "correoperfecto@gmail.com";
        usuario.Correo = correo;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void SetCorreo_CuandoElCorreoEsNull_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Correo = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetCorreo_CuandoElCorreoEsVacio_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Correo = string.Empty;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetCorreo_CuandoElCorreoNoContieneArrobaOPunto_TiraExcepcion()
    {
        var usuario = new Usuario();
        var mailSinArrobaNiPunto = "mailsinarrobanipuntocom";
        usuario.Correo = mailSinArrobaNiPunto;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetCorreo_CuandoElCorreoTieneMenosDe6Caracteres_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Correo = "@.com";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetCorreo_CuandoElCorreoTieneMasDe35Caracteres_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Correo = "tengodemasiadosdemasiadosdemasiadoscaracteres@gmail.com";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetCorreo_CuandoElCorreoContieneEspacio_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Correo = "correo con espacio@gmail.com";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void SetContrasena_CuandoContrasenaEsNull_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.Contrasena = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetContrasena_LaContrasenaDebeTenerAlMenos8Digitos_EnOtroCasoTiraExcepcion()
    {
        var usuario = new Usuario();
        var contrasena = "wa1!";
        usuario.Contrasena = contrasena;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetContrasena_LaContrasenaDebeTenerMenosDe18Digitos_EnOtroCasoTiraExcepcion()
    {
        var usuario = new Usuario();
        var contrasena = "contrasena1!MuyLarga";
        usuario.Contrasena = contrasena;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetContrsena_LaConstrasenaNoTieneMayusuculas_EntoncesTiraExcepcion()
    {
        var usuario = new Usuario();
        var contrasena = "contrsena1!";
        usuario.Contrasena = contrasena;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetContrsena_LaConstrasenaNoTieneMinusculas_EntoncesTiraExcepcion()
    {
        var usuario = new Usuario();
        var contrasena = "CONTRASENA1!";
        usuario.Contrasena = contrasena;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetContrasena_LaContrasenaNoTieneNingunNumero_EntoncesTiraExcepcion()
    {
        var usuario = new Usuario();
        var contrasena = "Contrasena!";
        usuario.Contrasena = contrasena;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetContrasena_LaContrsenaNoContieneNingunCaracterEspecial_EntoncesTiraExcepcion()
    {
        var usuario = new Usuario();
        var contrasena = "Contrasena1";
        usuario.Contrasena = contrasena;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void AgregarRol_CuandoElRolEsNulo_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.AgregarRol(null!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AgregarRol_SiYaTieneEseRol_TiraExcepcion()
    {
        var usuario = new Usuario();
        var rolAdministrador1 = new RolAdministrador();
        var rolAdministrador2 = new RolAdministrador();
        usuario.AgregarRol(rolAdministrador1);
        usuario.AgregarRol(rolAdministrador2);
    }

    [TestMethod]
    public void AgregarRol_CuandoElRolEsValido_AgregaElRolCorrectamente()
    {
        var usuario = new Usuario();
        var rolAdministrador = new RolAdministrador();
        var rolVisitante = new RolVisitante();
        var rolOperador = new RolOperadorDeAtracciones();
        usuario.AgregarRol(rolAdministrador);
        usuario.AgregarRol(rolOperador);
        usuario.AgregarRol(rolVisitante);
        Assert.AreEqual(3, usuario.Roles.Count);
    }

    [TestMethod]
    public void ConstructorNoVacio_ElUsuarioTieneUnaListaDeTicketsVacia()
    {
        var nombre = "Lamine";
        var apellido = "Yabien";
        var contrasena = "Contra!77";
        var correo = "correoultragod@gmail.comn";
        var usuario = new Usuario(nombre, apellido, correo, contrasena);
        Assert.AreEqual(0, usuario.Tickets.Count);
    }

    [TestMethod]
    public void ConstructorVacio_ElUsuarioTieneUnaListaDeTicketsVacia()
    {
        var usuario = new Usuario();
        Assert.AreEqual(0, usuario.Tickets.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void AgregarTicket_CuandoElTicketEsNulo_TiraExcepcion()
    {
        var usuario = new Usuario();
        usuario.AgregarTicket(null!);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AgregarTicket_CuandoYaTieneEseTicket_TiraExcepcion()
    {
        var usuario = new Usuario();
        var ticket = new Ticket("General", DateTime.Now, null);
        usuario.AgregarTicket(ticket);
        usuario.AgregarTicket(ticket);
    }

    [TestMethod]
    public void AgregarTicket_CuandoElTicketEsValido_AgregaElTicketCorrectamente()
    {
        var usuario = new Usuario();
        var ticket1 = new Ticket("General", DateTime.Now, null);
        var eventoTematico = new EventoTematico("Halloween", DateTime.Now, 100, 50);
        var ticket2 = new Ticket("Evento Especial", DateTime.Now, eventoTematico);
        usuario.AgregarTicket(ticket1);
        usuario.AgregarTicket(ticket2);
        Assert.AreEqual(2, usuario.Tickets.Count);
    }

    [TestMethod]
    public void AgregarTicket_CuandoSeAgregaUnTicket_ElTicketSeEncuentraEnLaLista()
    {
        var usuario = new Usuario();
        var ticket = new Ticket("General", DateTime.Now, null);
        usuario.AgregarTicket(ticket);
        Assert.IsTrue(usuario.Tickets.Contains(ticket));
        Assert.AreEqual(ticket.CodigoQR, usuario.Tickets[0].CodigoQR);
    }
}
