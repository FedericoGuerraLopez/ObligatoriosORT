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
    private Mock<ITicketServicio> _ticketServicioMock = null!;
    private Usuario _usuario = null!;
    private Mock<IRepoUsuario> _usuarioRepositorioMock = null!;
    private UsuarioServicio _usuarioServicio = null!;

    [TestInitialize]
    public void OnTestInitialize()
    {
        _usuarioRepositorioMock = new Mock<IRepoUsuario>(MockBehavior.Strict);
        _fechaHoraMock = new Mock<IFechaHoraServicio>(MockBehavior.Strict);
        _ticketServicioMock = new Mock<ITicketServicio>(MockBehavior.Strict);
        _usuarioServicio = new UsuarioServicio(
            _usuarioRepositorioMock.Object,
            _fechaHoraMock.Object,
            _ticketServicioMock.Object);
        _usuario = new Usuario();
    }

    [TestMethod]
    public void AgregarUsuario_LlamaAlRepositorioCorrectamente_EntoncesRetornaIdUsuarioCorrectamente()
    {
        var idUsuarioEsperado = Guid.NewGuid();
        _usuario.Correo = "correo@gmail.com";
        _usuarioRepositorioMock.Setup(r => r.EmailEnUso(_usuario.Correo)).Returns(false);
        _usuarioRepositorioMock.Setup(r => r.CrearUsuario(_usuario)).Returns(idUsuarioEsperado);
        Guid idRecibido = _usuarioServicio.CrearUsuario(_usuario, null);
        Assert.AreEqual(idUsuarioEsperado, idRecibido);
        _usuarioRepositorioMock.Verify(r => r.CrearUsuario(_usuario), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.EmailEnUso(_usuario.Correo), Times.Once);
    }

    [TestMethod]
    public void AgregarUsuario_CuandoElEmailEstaEnUso_EntoncesLanzaExcepcion()
    {
        _usuario.Correo = "correo@gmail.com";
        _usuarioRepositorioMock.Setup(r => r.EmailEnUso(_usuario.Correo)).Returns(true);
        Assert.ThrowsException<InvalidOperationException>(() => _usuarioServicio.CrearUsuario(_usuario, null));
        _usuarioRepositorioMock.Verify(r => r.CrearUsuario(It.IsAny<Usuario>()), Times.Never);
        _usuarioRepositorioMock.Verify(r => r.EmailEnUso(_usuario.Correo), Times.Once);
    }

    [TestMethod]
    public void AgregarUsuario_CuandoElUsuarioEsNull_EntoncesLanzaExcepcion()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _usuarioServicio.CrearUsuario(null!, null));
        _usuarioRepositorioMock.Verify(r => r.CrearUsuario(It.IsAny<Usuario>()), Times.Never);
    }

    [TestMethod]
    public void CrearUsuario_ConTicketsValidos_SeAgreganCorrectamente()
    {
        var idUsuarioEsperado = Guid.NewGuid();
        var ticketId1 = Guid.NewGuid();
        var ticketId2 = Guid.NewGuid();
        var ticketsIds = new List<Guid> { ticketId1, ticketId2 };
        var ticket1 = new Ticket("General", DateTime.Now, null);
        var ticket2 = new Ticket("General", DateTime.Now, null);
        _usuario.Correo = "correo@gmail.com";
        _usuarioRepositorioMock.Setup(r => r.EmailEnUso(_usuario.Correo)).Returns(false);
        _ticketServicioMock.Setup(s => s.ObtenerTicketPorQr(ticketId1)).Returns(ticket1);
        _ticketServicioMock.Setup(s => s.ObtenerTicketPorQr(ticketId2)).Returns(ticket2);
        _usuarioRepositorioMock.Setup(r => r.CrearUsuario(_usuario)).Returns(idUsuarioEsperado);
        Guid id = _usuarioServicio.CrearUsuario(_usuario, ticketsIds);
        Assert.AreEqual(idUsuarioEsperado, id);
        Assert.AreEqual(2, _usuario.Tickets.Count);
        _ticketServicioMock.Verify(s => s.ObtenerTicketPorQr(ticketId1), Times.Once);
        _ticketServicioMock.Verify(s => s.ObtenerTicketPorQr(ticketId2), Times.Once);
    }

    [TestMethod]
    public void CrearUsuario_ConTicketInexistente_LanzaExcepcion()
    {
        var ticketIdInexistente = Guid.NewGuid();
        var ticketsIds = new List<Guid> { ticketIdInexistente };
        _usuario.Correo = "correo@gmail.com";
        _usuarioRepositorioMock.Setup(r => r.EmailEnUso(_usuario.Correo)).Returns(false);
        _ticketServicioMock.Setup(s => s.ObtenerTicketPorQr(ticketIdInexistente))
            .Throws(new InvalidOperationException("El ticket no existe"));
        InvalidOperationException excepcion = Assert.ThrowsException<InvalidOperationException>(() =>
            _usuarioServicio.CrearUsuario(_usuario, ticketsIds));
        Assert.IsTrue(excepcion.Message.Contains("no existe en el sistema"));
        _usuarioRepositorioMock.Verify(r => r.CrearUsuario(It.IsAny<Usuario>()), Times.Never);
    }

    [TestMethod]
    public void CrearUsuario_SinTickets_CreaCorrectamente()
    {
        var idUsuarioEsperado = Guid.NewGuid();
        _usuario.Correo = "correo@gmail.com";
        _usuarioRepositorioMock.Setup(r => r.EmailEnUso(_usuario.Correo)).Returns(false);
        _usuarioRepositorioMock.Setup(r => r.CrearUsuario(_usuario)).Returns(idUsuarioEsperado);
        Guid id = _usuarioServicio.CrearUsuario(_usuario, null);
        Assert.AreEqual(idUsuarioEsperado, id);
        Assert.AreEqual(0, _usuario.Tickets.Count);
    }

    [TestMethod]
    public void EliminarUsuario_CuandoElUsuarioExiste_EntoncesLoEliminaCorrectamente()
    {
        var idEliminar = Guid.NewGuid();
        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(idEliminar)).Returns(true);
        _usuarioRepositorioMock.Setup(r => r.EliminarUsuario(idEliminar));
        _usuarioServicio.EliminarUsuario(idEliminar);
        _usuarioRepositorioMock.Verify(r => r.EliminarUsuario(idEliminar), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(idEliminar), Times.Once);
    }

    [TestMethod]
    public void EliminarUsuario_CuandoElUsuarioNoExiste_EntoncesLanzaExcepcion()
    {
        var idInexistente = Guid.NewGuid();
        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(idInexistente)).Returns(false);
        Assert.ThrowsException<InvalidOperationException>(() => _usuarioServicio.EliminarUsuario(idInexistente));
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(idInexistente), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.EliminarUsuario(It.IsAny<Guid>()), Times.Never);
    }

    [TestMethod]
    public void ObtenerUsuario_CuandoElUsuarioExiste_EntoncesDevuelveUsuarioCorrectamente()
    {
        var idUsuarioAObtener = Guid.NewGuid();
        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(idUsuarioAObtener)).Returns(true);
        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarioPorID(idUsuarioAObtener)).Returns(_usuario);
        Usuario usuarioDevuelto = _usuarioServicio.ObtenerUsuarioPorID(idUsuarioAObtener);
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(idUsuarioAObtener), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(idUsuarioAObtener), Times.Once);
        Assert.AreEqual(_usuario, usuarioDevuelto);
    }

    [TestMethod]
    public void ObtenerUsuario_CuandoElUsuarioNoExisteConEsaId_EntoncesLanzaExcepcion()
    {
        var idInexistente = Guid.NewGuid();
        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(idInexistente)).Returns(false);
        Assert.ThrowsException<InvalidOperationException>(() => _usuarioServicio.ObtenerUsuarioPorID(idInexistente));
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(idInexistente), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(It.IsAny<Guid>()), Times.Never);
    }

    [TestMethod]
    public void ObtenerUsuarios_CuandoHayUsuarios_EntoncesDevuelveListaDeUsuarios()
    {
        var listaEsperada = new List<Usuario> { _usuario };
        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarios()).Returns(listaEsperada);
        List<Usuario> listaRetorno = _usuarioServicio.ObtenerUsuarios();
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarios(), Times.Once);
        CollectionAssert.AreEqual(listaEsperada, listaRetorno);
    }

    [TestMethod]
    public void ObtenerUsuarios_CuandoNoHayUsuarios_EntoncesDevuelveListaDeUsuariosVacia()
    {
        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarios()).Returns([]);
        List<Usuario>? listaRetorno = _usuarioServicio.ObtenerUsuarios();
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarios(), Times.Once);
        Assert.AreEqual(0, listaRetorno.Count);
    }

    [TestMethod]
    public void ModificarUsuario_CuandoSiExiste_EntoncesModificaUsuarioCorrectamente()
    {
        var usuarioExistente = new Usuario
        {
            Nombre = "Maxi",
            Apellido = "Gomez",
            Correo = "Maxigomez9@gmail.com",
            Contrasena = "Maxigoles123!",
            Roles = [new RolAdministrador()]
        };
        Guid nfcUser = usuarioExistente.Nfc;

        var usuarioNuevo = new Usuario
        {
            Nombre = "Diego",
            Apellido = "Herazo",
            Correo = "Diego@gmail.com",
            Contrasena = "DiegoHerazo76!",
            Roles = [new RolOperadorDeAtracciones()]
        };

        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(nfcUser)).Returns(true);
        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarioPorID(nfcUser)).Returns(usuarioExistente);
        _usuarioRepositorioMock.Setup(r => r.ModificarUsuario(nfcUser, usuarioExistente));
        _usuarioServicio.ModificarUsuario(nfcUser, usuarioNuevo);
        Assert.AreEqual(usuarioExistente.Nombre, usuarioNuevo.Nombre);
        Assert.AreEqual(usuarioExistente.Apellido, usuarioNuevo.Apellido);
        Assert.AreEqual(usuarioExistente.Contrasena, usuarioNuevo.Contrasena);
        Assert.AreEqual(usuarioExistente.Roles, usuarioNuevo.Roles);
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(nfcUser), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(nfcUser), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ModificarUsuario(nfcUser, usuarioExistente), Times.Once);
    }

    [TestMethod]
    public void ModificarUsuario_CuandoNoExiste_EntoncesLanzaExcepcion()
    {
        var idInexistente = Guid.NewGuid();
        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(idInexistente)).Returns(false);
        Assert.ThrowsException<InvalidOperationException>(() =>
            _usuarioServicio.ModificarUsuario(idInexistente, _usuario));
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(idInexistente), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(It.IsAny<Guid>()), Times.Never);
        _usuarioRepositorioMock.Verify(r => r.ModificarUsuario(idInexistente, _usuario), Times.Never);
    }

    [TestMethod]
    public void TieneTicketValidoParaAtraccion_CuandoTicketEventoDeOtroDia_EntoncesLanzaInvalidOperation()
    {
        var usuarioId = Guid.NewGuid();
        var atraccionId = Guid.NewGuid();
        var ahora = new DateTime(2025, 10, 1, 12, 0, 0, DateTimeKind.Utc);
        var evento = new EventoTematico("Noche Y", ahora.AddDays(1), 100, 1);
        _usuario.Tickets = [new Ticket("Evento Especial", evento.FechaHora.Date, evento)];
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
        var evento = new EventoTematico("Noche Z", ahora, 100, 1);
        _usuario.Tickets = [new Ticket("Evento Especial", evento.FechaHora.Date, evento)];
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
        var evento = new EventoTematico("Noche X", ahora, 100, 1);
        var atrIncluida = new Atraccion { Id = atraccionId };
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
    public void ObtenerTop10VisitantesDelDia_CuandoVisitanteSinVisitasHoy_DevuelveListaVacia()
    {
        var hoy = new DateTime(2025, 10, 8, 10, 0, 0);
        _fechaHoraMock.Setup(f => f.ObtenerAhora()).Returns(hoy);

        var visitante = new RolVisitante(hoy.AddYears(-20), "VIP");
        visitante.Visita = new List<Visita>();

        var usuario = new Usuario("Juan", "Perez", "juan@test.com", "Pass123!");
        usuario.AgregarRol(visitante);

        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarios()).Returns(new List<Usuario> { usuario });

        List<Usuario> resultado = _usuarioServicio.ObtenerTop10VisitantesDelDia();

        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public void ObtenerTop10VisitantesDelDia_CuandoVisitanteConVisitasDeOtroDia_DevuelveListaVacia()
    {
        var hoy = new DateTime(2025, 10, 8, 10, 0, 0);
        _fechaHoraMock.Setup(f => f.ObtenerAhora()).Returns(hoy);

        var visitante = new RolVisitante(hoy.AddYears(-20), "VIP");
        var visitaAyer = new Visita
        {
            Id = Guid.NewGuid(),
            UsuarioId = Guid.NewGuid(),
            AtraccionId = Guid.NewGuid(),
            FechaVisita = hoy.AddDays(-1),
            Puntuacion = 100
        };
        visitante.Visita = new List<Visita> { visitaAyer };

        var usuario = new Usuario("Juan", "Perez", "juan@test.com", "Pass123!");
        usuario.AgregarRol(visitante);

        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarios()).Returns(new List<Usuario> { usuario });

        List<Usuario> resultado = _usuarioServicio.ObtenerTop10VisitantesDelDia();

        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public void ObtenerTop10VisitantesDelDia_DevuelveLos10ConMasPuntos()
    {
        var hoy = new DateTime(2025, 10, 8, 10, 0, 0);
        _fechaHoraMock.Setup(f => f.ObtenerAhora()).Returns(hoy);

        var usuarios = new List<Usuario>();

        for (var i = 0; i < 15; i++)
        {
            var visitante = new RolVisitante(hoy.AddYears(-20), "VIP");
            visitante.Visita = new List<Visita>
            {
                new() { FechaVisita = hoy.AddHours(1), Puntuacion = (i + 1) * 10 }
            };

            var usuario = new Usuario($"Usuario{i}", "Test", $"user{i}@test.com", "Pass123!");
            usuario.AgregarRol(visitante);
            usuarios.Add(usuario);
        }

        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarios()).Returns(usuarios);

        List<Usuario> resultado = _usuarioServicio.ObtenerTop10VisitantesDelDia();

        Assert.AreEqual(10, resultado.Count);

        var primerVisitante = resultado[0].Roles.OfType<RolVisitante>().First();
        Assert.AreEqual(150, primerVisitante.Visita!.Sum(v => v.Puntuacion));

        var ultimoVisitante = resultado[9].Roles.OfType<RolVisitante>().First();
        Assert.AreEqual(60, ultimoVisitante.Visita!.Sum(v => v.Puntuacion));
    }

    [TestMethod]
    public void ObtenerTop10VisitantesDelDia_SumaVariasVisitasDelMismoDia()
    {
        var hoy = new DateTime(2025, 10, 8, 10, 0, 0);
        _fechaHoraMock.Setup(f => f.ObtenerAhora()).Returns(hoy);

        var visitante = new RolVisitante(hoy.AddYears(-20), "VIP");
        visitante.Visita = new List<Visita>
        {
            new() { FechaVisita = hoy.AddHours(1), Puntuacion = 50 },
            new() { FechaVisita = hoy.AddHours(2), Puntuacion = 75 },
            new() { FechaVisita = hoy.AddHours(3), Puntuacion = 25 }
        };

        var usuario = new Usuario("Juan", "Perez", "juan@test.com", "Pass123!");
        usuario.AgregarRol(visitante);

        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarios()).Returns(new List<Usuario> { usuario });

        List<Usuario> resultado = _usuarioServicio.ObtenerTop10VisitantesDelDia();

        Assert.AreEqual(1, resultado.Count);

        var visitanteResultado = resultado[0].Roles.OfType<RolVisitante>().First();
        var puntosDelDia = visitanteResultado.Visita!
            .Where(v => v.FechaVisita >= hoy.Date && v.FechaVisita < hoy.Date.AddDays(1))
            .Sum(v => v.Puntuacion);
        Assert.AreEqual(150, puntosDelDia);
    }
}
