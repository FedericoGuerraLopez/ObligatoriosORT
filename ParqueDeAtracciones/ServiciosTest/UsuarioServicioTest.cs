using DataAccess.Repositorios.Interfaces;
using Dominio;
using Modelos.Request;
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
            _fechaHoraMock.Object);
        _usuario = new Usuario();
    }

    [TestMethod]
    public void AgregarUsuario_LlamaAlRepositorioCorrectamente_EntoncesRetornaIdUsuarioCorrectamente()
    {
        var idUsuarioEsperado = Guid.NewGuid();
        _usuario.Correo = "correo@gmail.com";
        _usuarioRepositorioMock.Setup(r => r.EmailEnUso(_usuario.Correo)).Returns(false);
        _usuarioRepositorioMock.Setup(r => r.CrearUsuario(_usuario)).Returns(idUsuarioEsperado);
        Guid idRecibido = _usuarioServicio.CrearUsuario(_usuario);

        Assert.AreEqual(idUsuarioEsperado, idRecibido);
        _usuarioRepositorioMock.Verify(r => r.CrearUsuario(_usuario), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.EmailEnUso(_usuario.Correo), Times.Once);
    }

    [TestMethod]
    public void AgregarUsuario_CuandoElEmailEstaEnUso_EntoncesLanzaExcepcion()
    {
        _usuario.Correo = "correo@gmail.com";
        _usuarioRepositorioMock.Setup(r => r.EmailEnUso(_usuario.Correo)).Returns(true);
        Assert.ThrowsException<InvalidOperationException>(() => _usuarioServicio.CrearUsuario(_usuario));
        _usuarioRepositorioMock.Verify(r => r.CrearUsuario(It.IsAny<Usuario>()), Times.Never);
        _usuarioRepositorioMock.Verify(r => r.EmailEnUso(_usuario.Correo), Times.Once);
    }

    [TestMethod]
    public void AgregarUsuario_CuandoElUsuarioEsNull_EntoncesLanzaExcepcion()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _usuarioServicio.CrearUsuario(null!));
        _usuarioRepositorioMock.Verify(r => r.CrearUsuario(It.IsAny<Usuario>()), Times.Never);
    }

    [TestMethod]
    public void CrearUsuario_SinTickets_CreaCorrectamente()
    {
        var idUsuarioEsperado = Guid.NewGuid();
        _usuario.Correo = "correo@gmail.com";
        _usuarioRepositorioMock.Setup(r => r.EmailEnUso(_usuario.Correo)).Returns(false);
        _usuarioRepositorioMock.Setup(r => r.CrearUsuario(_usuario)).Returns(idUsuarioEsperado);
        Guid id = _usuarioServicio.CrearUsuario(_usuario);
        Assert.AreEqual(idUsuarioEsperado, id);
        Assert.AreEqual(0, _usuario.Tickets.Count);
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
        List<Usuario> listaRetorno = _usuarioServicio.ObtenerUsuarios();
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
        Assert.AreEqual(1, usuarioExistente.Roles.Count);
        Assert.IsInstanceOfType(usuarioExistente.Roles[0], typeof(RolAdministrador));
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
        visitante.Visita = [];

        var usuario = new Usuario("Juan", "Perez", "juan@test.com", "Pass123!");
        usuario.AgregarRol(visitante);

        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarios()).Returns([usuario]);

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
        visitante.Visita = [visitaAyer];

        var usuario = new Usuario("Juan", "Perez", "juan@test.com", "Pass123!");
        usuario.AgregarRol(visitante);

        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarios()).Returns([usuario]);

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

        for(var i = 0; i < 15; i++)
        {
            var visitante = new RolVisitante(hoy.AddYears(-20), "VIP");

            var usuario = new Usuario($"Usuario{i}", "Test", $"user{i}@test.com", "Pass123!");
            usuario.AgregarRol(visitante);
            usuario.Visitas = [new Visita { FechaVisita = hoy.AddHours(1), Puntuacion = (i + 1) * 10 }];

            usuarios.Add(usuario);
        }

        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarios()).Returns(usuarios);

        List<Usuario> resultado = _usuarioServicio.ObtenerTop10VisitantesDelDia();

        Assert.AreEqual(10, resultado.Count);

        var primerUsuario = resultado[0];
        var puntosPrimero = primerUsuario.Visitas
            .Where(v => v.FechaVisita >= hoy.Date && v.FechaVisita < hoy.Date.AddDays(1))
            .Sum(v => v.Puntuacion);
        Assert.AreEqual(150, puntosPrimero);

        var ultimoUsuario = resultado[9];
        var puntosUltimo = ultimoUsuario.Visitas
            .Where(v => v.FechaVisita >= hoy.Date && v.FechaVisita < hoy.Date.AddDays(1))
            .Sum(v => v.Puntuacion);
        Assert.AreEqual(60, puntosUltimo);
    }

    [TestMethod]
    public void ObtenerTop10VisitantesDelDia_SumaVariasVisitasDelMismoDia()
    {
        var hoy = new DateTime(2025, 10, 8, 10, 0, 0);
        _fechaHoraMock.Setup(f => f.ObtenerAhora()).Returns(hoy);

        var visitante = new RolVisitante(hoy.AddYears(-20), "VIP");

        var usuario = new Usuario("Juan", "Perez", "juan@test.com", "Pass123!");
        usuario.AgregarRol(visitante);

        usuario.Visitas =
        [
            new Visita { FechaVisita = hoy.AddHours(1), Puntuacion = 50 },
            new Visita { FechaVisita = hoy.AddHours(2), Puntuacion = 75 },
            new Visita { FechaVisita = hoy.AddHours(3), Puntuacion = 25 }
        ];

        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarios()).Returns([usuario]);

        List<Usuario> resultado = _usuarioServicio.ObtenerTop10VisitantesDelDia();

        Assert.AreEqual(1, resultado.Count);

        var puntosDelDia = resultado[0].Visitas
            .Where(v => v.FechaVisita >= hoy.Date && v.FechaVisita < hoy.Date.AddDays(1))
            .Sum(v => v.Puntuacion);

        Assert.AreEqual(150, puntosDelDia);
    }

    [TestMethod]
    public void RegistrarVisitante_CuandoRequestEsNull_EntoncesLanzaArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _usuarioServicio.RegistrarVisitante(null!));
        _usuarioRepositorioMock.Verify(r => r.CrearUsuario(It.IsAny<Usuario>()), Times.Never);
    }

    [TestMethod]
    public void RegistrarVisitante_CuandoRolNoEsVisitante_EntoncesLanzaInvalidOperationException()
    {
        var req = new Modelos.Request.UsuarioRequest(
            "Juan",
            "Perez",
            "juan@example.com",
            "Pass123!",
            [new RolRequest("RolAdministrador", null, null)],
            null);

        Assert.ThrowsException<InvalidOperationException>(() => _usuarioServicio.RegistrarVisitante(req));
        _usuarioRepositorioMock.Verify(r => r.CrearUsuario(It.IsAny<Usuario>()), Times.Never);
    }

    [TestMethod]
    public void RegistrarVisitante_ConRolVisitante_EntoncesCreaUsuarioYDevuelveId()
    {
        var req = new Modelos.Request.UsuarioRequest(
            "Ana",
            "García",
            "ana@example.com",
            "ClaveFuerte1!",
            [new RolRequest("RolVisitante", new DateTime(2000, 5, 10), "VIP")],
            [Guid.NewGuid()]);

        var idEsperado = Guid.NewGuid();

        _usuarioRepositorioMock.Setup(r => r.EmailEnUso("ana@example.com")).Returns(false);
        _usuarioRepositorioMock.Setup(r => r.CrearUsuario(It.IsAny<Usuario>())).Returns(idEsperado);

        var id = _usuarioServicio.RegistrarVisitante(req);

        Assert.AreEqual(idEsperado, id);
        _usuarioRepositorioMock.Verify(r => r.EmailEnUso("ana@example.com"), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.CrearUsuario(It.IsAny<Usuario>()), Times.Once);
        _ticketServicioMock.Verify(s => s.ObtenerTicketPorQr(It.IsAny<Guid>()), Times.Never);
    }

    [TestMethod]
    public void ExisteUsuario_CuandoElUsuarioExiste_EntoncesDevuelveTrue()
    {
        var usuarioId = Guid.NewGuid();
        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(usuarioId)).Returns(true);

        var resultado = _usuarioServicio.ExisteUsuario(usuarioId);

        Assert.IsTrue(resultado);

        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(usuarioId), Times.Once);
    }

    [TestMethod]
    public void ExisteUsuario_CuandoElUsuarioNoExiste_EntoncesDevuelveFalse()
    {
        var usuarioId = Guid.NewGuid();
        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(usuarioId)).Returns(false);

        var resultado = _usuarioServicio.ExisteUsuario(usuarioId);

        Assert.IsFalse(resultado);
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(usuarioId), Times.Once);
    }

        [TestMethod]
    public void ModificarUsuario_CuandoAmbosTienenRolVisitante_ActualizaFechaNacimiento()
    {
        var idUsuario = Guid.NewGuid();
        var fechaOriginal = new DateTime(2010, 1, 1);
        var fechaNueva = new DateTime(2000, 5, 10);

        var rolVisitanteExistente = new RolVisitante(fechaOriginal, "VIP");
        var usuarioExistente = new Usuario("Juan", "Perez", "juan@test.com", "Pass123!");
        usuarioExistente.AgregarRol(rolVisitanteExistente);

        var rolVisitanteNuevo = new RolVisitante(fechaNueva, "VIP");
        var usuarioNuevo = new Usuario("Juan", "Perez", "juan@test.com", "Pass123!");
        usuarioNuevo.Roles = [rolVisitanteNuevo];

        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(idUsuario)).Returns(true);
        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarioPorID(idUsuario)).Returns(usuarioExistente);
        _usuarioRepositorioMock.Setup(r => r.ModificarUsuario(idUsuario, usuarioExistente));

        _usuarioServicio.ModificarUsuario(idUsuario, usuarioNuevo);

        Assert.AreEqual(fechaNueva, rolVisitanteExistente.FechaNacimiento);
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(idUsuario), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(idUsuario), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ModificarUsuario(idUsuario, usuarioExistente), Times.Once);
    }

    [TestMethod]
    public void ModificarUsuario_CuandoSoloNuevoTieneRolVisitante_NoModificaRolesExistentes()
    {
        var idUsuario = Guid.NewGuid();

        var usuarioExistente = new Usuario("Maxi", "Gomez", "maxi@test.com", "Pass123!")
        {
            Roles = [new RolAdministrador()]
        };

        var rolVisitanteNuevo = new RolVisitante(new DateTime(2000, 1, 1), "VIP");
        var usuarioNuevo = new Usuario("Maxi", "Gomez", "maxi@test.com", "Pass123!")
        {
            Roles = [rolVisitanteNuevo]
        };

        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(idUsuario)).Returns(true);
        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarioPorID(idUsuario)).Returns(usuarioExistente);
        _usuarioRepositorioMock.Setup(r => r.ModificarUsuario(idUsuario, usuarioExistente));

        _usuarioServicio.ModificarUsuario(idUsuario, usuarioNuevo);

        Assert.AreEqual(1, usuarioExistente.Roles.Count);
        Assert.IsInstanceOfType(usuarioExistente.Roles[0], typeof(RolAdministrador));
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(idUsuario), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(idUsuario), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ModificarUsuario(idUsuario, usuarioExistente), Times.Once);
    }

    [TestMethod]
    public void ModificarUsuario_CuandoSoloExistenteTieneRolVisitante_NoCambiaFechaNacimiento()
    {
        var idUsuario = Guid.NewGuid();
        var fechaOriginal = new DateTime(2010, 1, 1);

        var rolVisitanteExistente = new RolVisitante(fechaOriginal, "VIP");
        var usuarioExistente = new Usuario("Juan", "Perez", "juan@test.com", "Pass123!");
        usuarioExistente.AgregarRol(rolVisitanteExistente);

        var usuarioNuevo = new Usuario("Juan", "Perez", "juan@test.com", "Pass123!")
        {
            Roles = [new RolAdministrador()]
        };

        _usuarioRepositorioMock.Setup(r => r.ExisteUsuario(idUsuario)).Returns(true);
        _usuarioRepositorioMock.Setup(r => r.ObtenerUsuarioPorID(idUsuario)).Returns(usuarioExistente);
        _usuarioRepositorioMock.Setup(r => r.ModificarUsuario(idUsuario, usuarioExistente));

        _usuarioServicio.ModificarUsuario(idUsuario, usuarioNuevo);

        Assert.AreEqual(fechaOriginal, rolVisitanteExistente.FechaNacimiento);
        _usuarioRepositorioMock.Verify(r => r.ExisteUsuario(idUsuario), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ObtenerUsuarioPorID(idUsuario), Times.Once);
        _usuarioRepositorioMock.Verify(r => r.ModificarUsuario(idUsuario, usuarioExistente), Times.Once);
    }
}
