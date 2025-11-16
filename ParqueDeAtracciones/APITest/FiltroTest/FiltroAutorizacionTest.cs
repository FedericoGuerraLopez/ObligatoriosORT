using Dominio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;
using ParqueDeAtracciones.WebApi.Filtros;
using Servicios.Interfaces;

namespace APITest.FiltroTest;

[TestClass]
public class FiltroAutorizacionTest
{
    private FiltroAutorizacion _attribute = null!;
    private AuthorizationFilterContext _context = null!;
    private Mock<HttpContext> _httpContextMock = null!;
    private Mock<IServiceProvider> _servicioProviderMock = null!;
    private Mock<ISesionServicio> _sesionServicioMock = null!;
    private Dictionary<object, object?> _items = null!;
    private Usuario _usuarioEsperado = null!;

    public FiltroAutorizacionTest()
    {
        _attribute = new FiltroAutorizacion(typeof(string));
    }

    [TestInitialize]
    public void Initialize()
    {
        _usuarioEsperado = new Usuario();
        _items = new Dictionary<object, object?>();
        _httpContextMock = new Mock<HttpContext>(MockBehavior.Strict);
        _sesionServicioMock = new Mock<ISesionServicio>(MockBehavior.Strict);
        _servicioProviderMock = new Mock<IServiceProvider>(MockBehavior.Strict);
        _context = new AuthorizationFilterContext(
            new ActionContext(
                _httpContextMock.Object,
                new RouteData(),
                new ActionDescriptor()),
            new List<IFilterMetadata> { Capacity = 0 });
    }

    [TestMethod]
    public void OnAuthorization_CuandoEncabezadosVacios_Retorna401ConMensaje()
    {
        _httpContextMock.Setup(h => h.Request.Headers).Returns(new HeaderDictionary());

        _attribute.OnAuthorization(_context);

        IActionResult? respuesta = _context.Result;
        Assert.IsNotNull(respuesta);
        var respuestaConcreta = respuesta as UnauthorizedObjectResult;
        Assert.IsNotNull(respuestaConcreta);
        Assert.AreEqual("Se necesita el encabezado Authorization", respuestaConcreta.Value);
    }

    [TestMethod]
    public void OnAuthorization_CuandoTokenNoEsGuid_Retorna400ConMensaje()
    {
        var headers = new HeaderDictionary { ["Authorization"] = "not-a-guid" };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);

        _attribute.OnAuthorization(_context);

        IActionResult? respuesta = _context.Result;
        Assert.IsNotNull(respuesta);
        var respuestaConcreta = respuesta as BadRequestObjectResult;
        Assert.IsNotNull(respuestaConcreta);
        Assert.AreEqual("Formato de token inválido", respuestaConcreta.Value);
    }

    [TestMethod]
    public void OnAuthorization_CuandoServicioSesionEsNull_LanzaInvalidOperationException()
    {
        var headers = new HeaderDictionary { ["Authorization"] = Guid.NewGuid().ToString() };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);
        _servicioProviderMock.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(null!);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(_servicioProviderMock.Object);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _attribute.OnAuthorization(_context));
    }

    [TestMethod]
    public void OnAuthorization_CuandoRolNoPermitido_Retorna403()
    {
        var token = Guid.NewGuid().ToString();
        var headers = new HeaderDictionary { ["Authorization"] = token };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);
        _sesionServicioMock.Setup(s => s.ObtenerRolesPorSession(It.IsAny<Guid>()))
            .Returns(["Int32"]);
        _sesionServicioMock.Setup(s => s.ObtenerUsuarioPorToken(It.IsAny<Guid>())).Verifiable();
        _servicioProviderMock.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(_sesionServicioMock.Object);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(_servicioProviderMock.Object);

        _attribute.OnAuthorization(_context);

        IActionResult? respueste = _context.Result;
        Assert.IsNotNull(respueste);
        var estado = respueste as StatusCodeResult;
        Assert.IsNotNull(estado);
        Assert.AreEqual(403, estado.StatusCode);
        _sesionServicioMock.Verify(s => s.ObtenerRolesPorSession(It.IsAny<Guid>()), Times.Once);
        _sesionServicioMock.Verify(s => s.ObtenerUsuarioPorToken(It.IsAny<Guid>()), Times.Never);
    }

    [TestMethod]
    public void OnAuthorization_CuandoRolPermitido_AgregaUsuarioEnItemsYNoSeteaResultado()
    {
        var guid = Guid.NewGuid();
        var headers = new HeaderDictionary { ["Authorization"] = guid.ToString() };
        _attribute = new FiltroAutorizacion(typeof(string), typeof(int));
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);
        _httpContextMock.SetupGet(h => h.Items).Returns(_items);
        _sesionServicioMock.Setup(s => s.ObtenerRolesPorSession(guid))
            .Returns(["Double", "String"]);
        _sesionServicioMock.Setup(s => s.ObtenerUsuarioPorToken(guid)).Returns(_usuarioEsperado);
        _servicioProviderMock.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(_sesionServicioMock.Object);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(_servicioProviderMock.Object);

        _attribute.OnAuthorization(_context);

        Assert.IsNull(_context.Result);
        Assert.IsTrue(_context.HttpContext.Items.ContainsKey("usuario"));
        Assert.AreSame(_usuarioEsperado, _context.HttpContext.Items["usuario"]);
        _sesionServicioMock.Verify(s => s.ObtenerRolesPorSession(guid), Times.Once);
        _sesionServicioMock.Verify(s => s.ObtenerUsuarioPorToken(guid), Times.Once);
    }

    [TestMethod]
    public void Constructor_CuandoArrayVacio_LanzaArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => new FiltroAutorizacion());
    }

    [TestMethod]
    public void Constructor_CuandoArrayEsNull_LanzaArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => new FiltroAutorizacion(null!));
    }

    [TestMethod]
    public void OnAuthorization_CuandoRolCoincideConSegundoRolPermitido_Autoriza()
    {
        var guid = Guid.NewGuid();
        var headers = new HeaderDictionary { ["Authorization"] = guid.ToString() };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);
        _httpContextMock.SetupGet(h => h.Items).Returns(_items);
        _attribute = new FiltroAutorizacion(typeof(string), typeof(int), typeof(double));
        _sesionServicioMock.Setup(s => s.ObtenerRolesPorSession(guid))
            .Returns(["Int32"]);
        _sesionServicioMock.Setup(s => s.ObtenerUsuarioPorToken(guid)).Returns(_usuarioEsperado);
        _servicioProviderMock.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(_sesionServicioMock.Object);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(_servicioProviderMock.Object);

        _attribute.OnAuthorization(_context);

        Assert.IsNull(_context.Result);
        Assert.IsTrue(_context.HttpContext.Items.ContainsKey("usuario"));
    }

    [TestMethod]
    public void OnAuthorization_CuandoRolCoincideConTercerRolPermitido_Autoriza()
    {
        var guid = Guid.NewGuid();
        var headers = new HeaderDictionary { ["Authorization"] = guid.ToString() };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);
        _httpContextMock.SetupGet(h => h.Items).Returns(_items);
        _attribute = new FiltroAutorizacion(typeof(string), typeof(int), typeof(double));
        _sesionServicioMock.Setup(s => s.ObtenerRolesPorSession(guid))
            .Returns(["Double"]);
        _sesionServicioMock.Setup(s => s.ObtenerUsuarioPorToken(guid)).Returns(_usuarioEsperado);
        _servicioProviderMock.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(_sesionServicioMock.Object);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(_servicioProviderMock.Object);

        _attribute.OnAuthorization(_context);

        Assert.IsNull(_context.Result);
        Assert.IsTrue(_context.HttpContext.Items.ContainsKey("usuario"));
    }

    [TestMethod]
    public void OnAuthorization_CuandoTokenVacioEnLugarDeNull_Retorna401()
    {
        var headers = new HeaderDictionary { ["Authorization"] = string.Empty };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);

        _attribute.OnAuthorization(_context);

        Assert.IsNotNull(_context.Result);
        var resultado = _context.Result as UnauthorizedObjectResult;
        Assert.IsNotNull(resultado);
    }
}
