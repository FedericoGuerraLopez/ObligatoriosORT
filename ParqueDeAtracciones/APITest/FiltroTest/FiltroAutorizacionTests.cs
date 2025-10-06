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
public class FiltroAutorizacionTests
{
    private FiltroAutorizacion _attribute = null!;
    private AuthorizationFilterContext _context = null!;
    private Mock<HttpContext> _httpContextMock = null!;

    public FiltroAutorizacionTests()
    {
        // Por defecto, solo se permite el rol cuyo Name sea "String"
        _attribute = new FiltroAutorizacion(typeof(string));
    }

    [TestInitialize]
    public void Initialize()
    {
        _httpContextMock = new Mock<HttpContext>(MockBehavior.Strict);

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

        IActionResult? response = _context.Result;
        Assert.IsNotNull(response);

        var concreteResponse = response as UnauthorizedObjectResult;
        Assert.IsNotNull(concreteResponse);
        Assert.AreEqual("Se necesita el encabezado Authorization", concreteResponse!.Value);
    }

    [TestMethod]
    public void OnAuthorization_CuandoTokenNoEsGuid_Retorna400ConMensaje()
    {
        var headers = new HeaderDictionary { ["Authorization"] = "not-a-guid" };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);

        _attribute.OnAuthorization(_context);

        IActionResult? response = _context.Result;
        Assert.IsNotNull(response);

        var concreteResponse = response as BadRequestObjectResult;
        Assert.IsNotNull(concreteResponse);
        Assert.AreEqual("Formato de token inválido", concreteResponse!.Value);
    }

    [TestMethod]
    public void OnAuthorization_CuandoServicioSesionEsNull_LanzaInvalidOperationException()
    {
        var headers = new HeaderDictionary { ["Authorization"] = Guid.NewGuid().ToString() };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);

        var sp = new Mock<IServiceProvider>(MockBehavior.Strict);
        sp.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(null);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(sp.Object);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _attribute.OnAuthorization(_context));
    }

    [TestMethod]
    public void OnAuthorization_CuandoRolNoPermitido_Retorna403()
    {
        var token = Guid.NewGuid().ToString();
        var headers = new HeaderDictionary { ["Authorization"] = token };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);

        var sesionMock = new Mock<ISesionServicio>(MockBehavior.Strict);

        sesionMock.Setup(s => s.ObtenerRolesPorSession(It.IsAny<Guid>()))
                  .Returns(new List<string> { "Int32" });
        sesionMock.Setup(s => s.ObtenerUsuarioIdPorToken(It.IsAny<Guid>())).Verifiable();

        var sp = new Mock<IServiceProvider>(MockBehavior.Strict);
        sp.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(sesionMock.Object);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(sp.Object);

        _attribute.OnAuthorization(_context);

        IActionResult? response = _context.Result;
        Assert.IsNotNull(response);
        var status = response as StatusCodeResult;
        Assert.IsNotNull(status);
        Assert.AreEqual(403, status!.StatusCode);

        sesionMock.Verify(s => s.ObtenerRolesPorSession(It.IsAny<Guid>()), Times.Once);
        sesionMock.Verify(s => s.ObtenerUsuarioIdPorToken(It.IsAny<Guid>()), Times.Never);
    }

    [TestMethod]
    public void OnAuthorization_CuandoRolPermitido_AgregaUsuarioEnItemsYNoSeteaResultado()
    {
        var guid = Guid.NewGuid();
        var headers = new HeaderDictionary { ["Authorization"] = guid.ToString() };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);

        var items = new Dictionary<object, object?>();
        _httpContextMock.SetupGet(h => h.Items).Returns(items);

        _attribute = new FiltroAutorizacion(typeof(string), typeof(int));

        var expectedUser = new Usuario();

        var sesionMock = new Mock<ISesionServicio>(MockBehavior.Strict);
        sesionMock.Setup(s => s.ObtenerRolesPorSession(guid))
                  .Returns(new List<string> { "Double", "String" });
        sesionMock.Setup(s => s.ObtenerUsuarioIdPorToken(guid)).Returns(expectedUser);

        var sp = new Mock<IServiceProvider>(MockBehavior.Strict);
        sp.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(sesionMock.Object);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(sp.Object);

        _attribute.OnAuthorization(_context);

        Assert.IsNull(_context.Result);
        Assert.IsTrue(_context.HttpContext.Items.ContainsKey("usuario"));
        Assert.AreSame(expectedUser, _context.HttpContext.Items["usuario"]);

        sesionMock.Verify(s => s.ObtenerRolesPorSession(guid), Times.Once);
        sesionMock.Verify(s => s.ObtenerUsuarioIdPorToken(guid), Times.Once);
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

        var items = new Dictionary<object, object?>();
        _httpContextMock.SetupGet(h => h.Items).Returns(items);

        _attribute = new FiltroAutorizacion(typeof(string), typeof(int), typeof(double));

        var expectedUser = new Usuario();

        var sesionMock = new Mock<ISesionServicio>(MockBehavior.Strict);
        sesionMock.Setup(s => s.ObtenerRolesPorSession(guid))
                  .Returns(new List<string> { "Int32" });
        sesionMock.Setup(s => s.ObtenerUsuarioIdPorToken(guid)).Returns(expectedUser);

        var sp = new Mock<IServiceProvider>(MockBehavior.Strict);
        sp.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(sesionMock.Object);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(sp.Object);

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

        var items = new Dictionary<object, object?>();
        _httpContextMock.SetupGet(h => h.Items).Returns(items);

        _attribute = new FiltroAutorizacion(typeof(string), typeof(int), typeof(double));

        var expectedUser = new Usuario();

        var sesionMock = new Mock<ISesionServicio>(MockBehavior.Strict);
        sesionMock.Setup(s => s.ObtenerRolesPorSession(guid))
                  .Returns(new List<string> { "Double" });
        sesionMock.Setup(s => s.ObtenerUsuarioIdPorToken(guid)).Returns(expectedUser);

        var sp = new Mock<IServiceProvider>(MockBehavior.Strict);
        sp.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(sesionMock.Object);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(sp.Object);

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
        var result = _context.Result as UnauthorizedObjectResult;
        Assert.IsNotNull(result);
    }
}
