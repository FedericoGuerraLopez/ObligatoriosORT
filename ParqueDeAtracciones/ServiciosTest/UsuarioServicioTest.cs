using DataAccess.Repositorios.Interfaces;
using Dominio;
using Moq;
using Servicios;
using Servicios.Interfaces;

namespace ServiciosTest;

[TestClass]
public class UsuarioServicioTest
{
    private Mock<IFechaHoraServicio> _fechaHoraMock = null!;
    private Usuario _usuario = null!;
    private Mock<IRepoUsuario> _usuarioRepositorioMock = null!;
    private UsuarioServicio _usuarioServicio = null!;

    [TestInitialize]
    public void OnTestInitialize()
    {
        _usuarioRepositorioMock = new Mock<IRepoUsuario>(MockBehavior.Strict);
        _fechaHoraMock = new Mock<IFechaHoraServicio>(MockBehavior.Strict);
        _usuarioServicio = new UsuarioServicio(_usuarioRepositorioMock.Object, _fechaHoraMock.Object);
        _usuario = new Usuario();
    }

    [TestMethod]
    public void AgregarUsuario_LlamaAlRepositorioCorrectamente_EntoncesRetornaIdUsuarioCorrectamente()
    {
        var idUsuarioEsperado = Guid.NewGuid();
        _usuario.Correo = "correo@gmail.com";
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.EmailEnUso(_usuario.Correo)).Returns(false);
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.CrearUsuario(It.IsAny<Usuario>()))
            .Returns(idUsuarioEsperado);
        Guid idRecibido = _usuarioServicio.CrearUsuario(_usuario);
        Assert.AreEqual(idUsuarioEsperado, idRecibido);
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.CrearUsuario(It.IsAny<Usuario>()), Times.Once());
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.EmailEnUso(_usuario.Correo), Times.Once());
    }

    [TestMethod]
    public void AgregarUsuario_CuandoElEmailEstaEnUso_EntoncesLanzaExcepcion()
    {
        _usuario.Correo = "correo@gmail.com";
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.EmailEnUso(_usuario.Correo)).Returns(true);
        Assert.ThrowsException<InvalidOperationException>(() => _usuarioServicio.CrearUsuario(_usuario));
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.CrearUsuario(It.IsAny<Usuario>()), Times.Never);
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.EmailEnUso(_usuario.Correo), Times.Once());
    }

    [TestMethod]
    public void AgregarUsuario_CuandoElUsuarioEsNull_EntoncesLanzaExcepcion()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _usuarioServicio.CrearUsuario(null!));
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.CrearUsuario(It.IsAny<Usuario>()), Times.Never);
    }

    [TestMethod]
    public void EliminarUsuario_CuandoElUsuarioExiste_EntoncesLoEliminaCorrectamente()
    {
        var idEliminar = Guid.NewGuid();
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.ExisteUsuario(idEliminar)).Returns(true);
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.EliminarUsuario(idEliminar));
        _usuarioServicio.EliminarUsuario(idEliminar);
        _usuarioRepositorioMock.Verify(r => r.EliminarUsuario(idEliminar), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(idEliminar), Times.Once);
    }

    [TestMethod]
    public void EliminarUsuario_CuandoElUsuarioNoExiste_EntoncesLanzaExcepcion()
    {
        var idInexistente = Guid.NewGuid();
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.ExisteUsuario(idInexistente)).Returns(false);
        Assert.ThrowsException<InvalidOperationException>(() => _usuarioServicio.EliminarUsuario(idInexistente));
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.ExisteUsuario(idInexistente), Times.Once());
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.EliminarUsuario(It.IsAny<Guid>()), Times.Never());
    }

    [TestMethod]
    public void ObtenerUsuario_CuandoElUsuarioExiste_EntoncesDevuelveUsuarioCorrectamente()
    {
        var idUsuarioAObtener = Guid.NewGuid();
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.ExisteUsuario(idUsuarioAObtener)).Returns(true);
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.ObtenerUsuarioPorID(idUsuarioAObtener))
            .Returns(_usuario);
        Usuario? usuarioDevuelto = _usuarioServicio.ObtenerUsuarioPorID(idUsuarioAObtener);
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.ExisteUsuario(idUsuarioAObtener), Times.Once());
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.ObtenerUsuarioPorID(idUsuarioAObtener), Times.Once);
        Assert.AreEqual(_usuario, usuarioDevuelto);
    }

    [TestMethod]
    public void ObtenerUsuario_CuandoElUsuarioNoExisteConEsaId_EntoncesLanzaExcepcion()
    {
        var idInexistente = Guid.NewGuid();
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.ExisteUsuario(idInexistente)).Returns(false);
        Assert.ThrowsException<InvalidOperationException>(() => _usuarioServicio.ObtenerUsuarioPorID(idInexistente));
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.ExisteUsuario(idInexistente), Times.Once());
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.ObtenerUsuarioPorID(It.IsAny<Guid>()), Times.Never());
    }

    [TestMethod]
    public void ObtenerUsuarios_CuandoHayUsuarios_EntoncesDevuelveListaDeUsuarios()
    {
        var listaEsperada = new List<Usuario> { _usuario };
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.ObtenerUsuarios()).Returns(listaEsperada);
        List<Usuario> listaRetorno = _usuarioServicio.ObtenerUsuarios();
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.ObtenerUsuarios(), Times.Once);
        CollectionAssert.AreEqual(listaEsperada, listaRetorno);
    }

    [TestMethod]
    public void ObtenerUsuarios_CuandoNoHayUsuarios_EntoncesDevuelveListaDeUsuariosVacia()
    {
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.ObtenerUsuarios()).Returns([]);
        List<Usuario>? listaRetorno = _usuarioServicio.ObtenerUsuarios();
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.ObtenerUsuarios(), Times.Once);
        Assert.AreEqual(0, listaRetorno.Count);
    }

    [TestMethod]
    public void ModificarUsuario_CuandoSiExiste_EntoncesModificaUsuarioCorrectamente()
    {
        var usuarioExistente = new Usuario();
        Guid nfcUser = usuarioExistente.Nfc;
        usuarioExistente.Nombre = "Maxi";
        usuarioExistente.Apellido = "Gomez";
        usuarioExistente.Correo = "Maxigomez9@gmail.com";
        usuarioExistente.Contrasena = "Maxigoles123.";
        var rol = new RolAdministrador();
        var rol2 = new RolOperadorDeAtracciones();
        List<Rol> roles = [rol];
        List<Rol> roles2 = [rol2];
        usuarioExistente.Roles = roles;

        var usuarioNuevo = new Usuario
        {
            Nombre = "Diego",
            Apellido = "Herazo",
            Correo = "Diego@gmail.com",
            Contrasena = "DiegoHerazo76.",
            Roles = roles2
        };

        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.ExisteUsuario(nfcUser)).Returns(true);
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.ObtenerUsuarioPorID(nfcUser)).Returns(usuarioExistente);
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.ModificarUsuario(nfcUser, usuarioExistente));
        _usuarioServicio.ModificarUsuario(nfcUser, usuarioNuevo);
        Assert.AreEqual(usuarioExistente.Nombre, usuarioNuevo.Nombre);
        Assert.AreEqual(usuarioExistente.Apellido, usuarioNuevo.Apellido);
        Assert.AreEqual(usuarioExistente.Contrasena, usuarioNuevo.Contrasena);
        Assert.AreEqual(usuarioExistente.Roles, usuarioNuevo.Roles);
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.ExisteUsuario(nfcUser), Times.Once);
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.ObtenerUsuarioPorID(nfcUser), Times.Once);
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.ModificarUsuario(nfcUser, usuarioExistente),
            Times.Once);
    }

    [TestMethod]
    public void ModificarUsuario_CuandoNoExiste_EntoncesLanzaExcepcion()
    {
        var idInexistente = Guid.NewGuid();
        _usuarioRepositorioMock.Setup(metodoRepo => metodoRepo.ExisteUsuario(idInexistente)).Returns(false);
        Assert.ThrowsException<InvalidOperationException>(() =>
            _usuarioServicio.ModificarUsuario(idInexistente, _usuario));
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.ExisteUsuario(idInexistente), Times.Once);
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.ObtenerUsuarioPorID(It.IsAny<Guid>()), Times.Never);
        _usuarioRepositorioMock.Verify(metodoRepo => metodoRepo.ModificarUsuario(idInexistente, _usuario), Times.Never);
    }

    [TestMethod]
    public void TieneTicketValidoParaAtraccion_CuandoTicketEventoDeOtroDia_EntoncesLanzaInvalidOperation()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var ahora = new DateTime(2025, 10, 1, 12, 0, 0, DateTimeKind.Utc);

        var evento = new EventoTematico("Noche Y", ahora.AddDays(1), 100, 0);

        _usuario.Tickets = [new("Evento Especial", evento.FechaHora.Date, evento)];

        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(_usuario);
        _fechaHoraMock.Setup(f => f.ObtenerAhora()).Returns(ahora);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _usuarioServicio.TieneTicketValidoParaAtraccion(usuarioId, atraccionId));

        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(usuarioId), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(usuarioId), Times.Once);
        _fechaHoraMock.Verify(f => f.ObtenerAhora(), Times.Once);
    }

    [TestMethod]
    public void TieneTicketValidoParaAtraccion_CuandoTicketEventoNoIncluyeAtraccion_EntoncesLanzaInvalidOperation()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var ahora = new DateTime(2025, 10, 1, 12, 0, 0, DateTimeKind.Utc);

        var evento = new EventoTematico("Noche Z", ahora, 100, 0);
        _usuario.Tickets = [new("Evento Especial", evento.FechaHora.Date, evento)];

        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(_usuario);
        _fechaHoraMock.Setup(f => f.ObtenerAhora()).Returns(ahora);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _usuarioServicio.TieneTicketValidoParaAtraccion(usuarioId, atraccionId));

        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(usuarioId), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(usuarioId), Times.Once);
        _fechaHoraMock.Verify(f => f.ObtenerAhora(), Times.Once);
    }

    [TestMethod]
    public void TieneTicketValidoParaAtraccion_CuandoUsuarioNoExiste_EntoncesLanzaKeyNotFound()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();

        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(usuarioId)).Returns(false);

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _usuarioServicio.TieneTicketValidoParaAtraccion(usuarioId, atraccionId));

        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(usuarioId), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(It.IsAny<Guid>()), Times.Never);
        _fechaHoraMock.Verify(f => f.ObtenerAhora(), Times.Never);
    }

    [TestMethod]
    public void TieneTicketValidoParaAtraccion_CuandoTicketGeneralHoy_EntoncesDevuelveTrue()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var ahora = new DateTime(2025, 10, 1, 12, 0, 0, DateTimeKind.Utc);

        _usuario.Tickets = [new Ticket("General", ahora.Date, null)];

        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(_usuario);
        _fechaHoraMock.Setup(f => f.ObtenerAhora()).Returns(ahora);

        var result = _usuarioServicio.TieneTicketValidoParaAtraccion(usuarioId, atraccionId);

        Assert.IsTrue(result);
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(usuarioId), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(usuarioId), Times.Once);
        _fechaHoraMock.Verify(f => f.ObtenerAhora(), Times.Once);
    }

    [TestMethod]
    public void TieneTicketValidoParaAtraccion_CuandoTicketGeneralOtraFecha_EntoncesLanzaInvalidOperation()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var ahora = new DateTime(2025, 10, 1, 12, 0, 0, DateTimeKind.Utc);

        // General con fecha distinta de hoy => no valida; al no haber otros tickets válidos, debe lanzar
        _usuario.Tickets = [new Ticket("General", ahora.AddDays(1).Date, null)];

        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(_usuario);
        _fechaHoraMock.Setup(f => f.ObtenerAhora()).Returns(ahora);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _usuarioServicio.TieneTicketValidoParaAtraccion(usuarioId, atraccionId));

        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(usuarioId), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(usuarioId), Times.Once);
        _fechaHoraMock.Verify(f => f.ObtenerAhora(), Times.Once);
    }

    [TestMethod]
    public void TieneTicketValidoParaAtraccion_CuandoTicketEventoHoyIncluyeAtraccion_EntoncesDevuelveTrue()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var ahora = new DateTime(2025, 10, 1, 12, 0, 0, DateTimeKind.Utc);

        var evento = new EventoTematico("Noche X", ahora, 100, 0);

        var atrIncluida = new Atraccion();
        atrIncluida.Id = atraccionId;
        evento.Atracciones.Add(atrIncluida);

        _usuario.Tickets = [new Ticket("Evento Especial", evento.FechaHora.Date, evento)];

        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(_usuario);
        _fechaHoraMock.Setup(f => f.ObtenerAhora()).Returns(ahora);

        var result = _usuarioServicio.TieneTicketValidoParaAtraccion(usuarioId, atraccionId);

        Assert.IsTrue(result);
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(usuarioId), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(usuarioId), Times.Once);
        _fechaHoraMock.Verify(f => f.ObtenerAhora(), Times.Once);
    }

    [TestMethod]
    public void TieneTicketValidoParaAtraccion_CuandoTicketGeneralConFechaDeHoy_EntoncesDevuelveTrue()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var ahora = new DateTime(2025, 10, 1, 12, 0, 0, DateTimeKind.Utc);
        _usuario.Tickets = new List<Ticket> { new Ticket("General", ahora.Date, null) };

        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);
        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarioPorID(usuarioId)).Returns(_usuario);
        _fechaHoraMock.Setup(f => f.ObtenerAhora()).Returns(ahora);

        var result = _usuarioServicio.TieneTicketValidoParaAtraccion(usuarioId, atraccionId);

        Assert.IsTrue(result);
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(usuarioId), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(usuarioId), Times.Once);
        _fechaHoraMock.Verify(f => f.ObtenerAhora(), Times.Once);
    }
}
