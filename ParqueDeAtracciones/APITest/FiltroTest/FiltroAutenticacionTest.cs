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
public class FiltroAutenticacionTest
{
    private AuthorizationFilterContext _context = null!;
    private FiltroAutenticacion _filtro = null!;
    private Mock<HttpContext> _httpContextMock = null!;
    private Mock<IServiceProvider> _servicioProviderMock = null!;
    private Mock<ISesionServicio> _sesionServicioMock = null!;

    [TestInitialize]
    public void Init()
    {
        _filtro = new FiltroAutenticacion();
        _httpContextMock = new Mock<HttpContext>(MockBehavior.Strict);

        _context = new AuthorizationFilterContext(
            new ActionContext(
                _httpContextMock.Object,
                new RouteData(),
                new ActionDescriptor()),
            new List<IFilterMetadata> { Capacity = 0 });

        _servicioProviderMock = new Mock<IServiceProvider>(MockBehavior.Strict);

        _sesionServicioMock = new Mock<ISesionServicio>(MockBehavior.Strict);
    }

    [TestMethod]
    public void OnAuthorization_SinAuthorizationHeader_Retorna401ConMensaje()
    {
        _httpContextMock.Setup(h => h.Request.Headers).Returns(new HeaderDictionary());

        _filtro.OnAuthorization(_context);

        Assert.IsInstanceOfType(_context.Result, typeof(UnauthorizedObjectResult));
        var resultado = (UnauthorizedObjectResult)_context.Result!;
        Assert.AreEqual("Se necesita el encabezado Authorization", resultado.Value);
    }

    [TestMethod]
    public void OnAuthorization_TokenNoEsGuid_Retorna400ConMensaje()
    {
        var headers = new HeaderDictionary { ["Authorization"] = "no-es-un-guid" };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);

        _filtro.OnAuthorization(_context);

        Assert.IsInstanceOfType(_context.Result, typeof(BadRequestObjectResult));
        var respuesta = (BadRequestObjectResult)_context.Result!;
        Assert.AreEqual("Formato de token inválido", respuesta.Value);
    }

    [TestMethod]
    public void OnAuthorization_GetServiceDevuelveNull_LanzaInvalidOperationException()
    {
        var headers = new HeaderDictionary { ["Authorization"] = Guid.NewGuid().ToString() };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);
        _servicioProviderMock.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(null!);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(_servicioProviderMock.Object);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _filtro.OnAuthorization(_context));
    }

    [TestMethod]
    public void OnAuthorization_TokenValido_SesionInvalida_Retorna401ConMensaje()
    {
        var token = Guid.NewGuid().ToString();
        var headers = new HeaderDictionary { ["Authorization"] = token };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);
        _sesionServicioMock.Setup(s => s.EsValida(It.IsAny<Guid>())).Returns(false);
        _servicioProviderMock.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(_sesionServicioMock.Object);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(_servicioProviderMock.Object);

        _filtro.OnAuthorization(_context);

        Assert.IsInstanceOfType(_context.Result, typeof(UnauthorizedObjectResult));
        var respuesta = (UnauthorizedObjectResult)_context.Result!;
        Assert.AreEqual("El token no corresponde a un usuario válido", respuesta.Value);
    }

    [TestMethod]
    public void OnAuthorization_TokenValido_SesionValida_NoSeteaResultadoYLlamaEsValida()
    {
        var guid = Guid.NewGuid();
        var headers = new HeaderDictionary { ["Authorization"] = guid.ToString() };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);
        _sesionServicioMock.Setup(s => s.EsValida(guid)).Returns(true);
        _servicioProviderMock.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(_sesionServicioMock.Object);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(_servicioProviderMock.Object);

        _filtro.OnAuthorization(_context);

        Assert.IsNull(_context.Result, "Si la sesión es válida no debe setearse un resultado.");
        _sesionServicioMock.Verify(s => s.EsValida(guid), Times.Once);
    }
}
