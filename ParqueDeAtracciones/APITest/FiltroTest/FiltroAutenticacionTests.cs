using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ParqueDeAtracciones.WebApi.Filtros;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Tests.Filtros;

[TestClass]
public class FiltroAutenticacionTests
{
    private Mock<HttpContext> _httpContextMock = null!;
    private AuthorizationFilterContext _context = null!;
    private FiltroAutenticacion _filtro = null!;

    [TestInitialize]
    public void Init()
    {
        _filtro = new FiltroAutenticacion();
        _httpContextMock = new Mock<HttpContext>(MockBehavior.Strict);

        _context = new AuthorizationFilterContext(
            new ActionContext(
                _httpContextMock.Object,
                new RouteData(),
                new ActionDescriptor()
            ),
            new List<IFilterMetadata>()
        );
    }

    // === Header faltante ===
    [TestMethod]
    public void OnAuthorization_SinAuthorizationHeader_Retorna401ConMensaje()
    {
        _httpContextMock.Setup(h => h.Request.Headers).Returns(new HeaderDictionary());

        _filtro.OnAuthorization(_context);

        Assert.IsInstanceOfType(_context.Result, typeof(UnauthorizedObjectResult));
        var res = (UnauthorizedObjectResult)_context.Result!;
        Assert.AreEqual("Se necesita el encabezado Authorization", res.Value);
    }

    // === Token no GUID ===
    [TestMethod]
    public void OnAuthorization_TokenNoEsGuid_Retorna400ConMensaje()
    {
        var headers = new HeaderDictionary { ["Authorization"] = "no-es-un-guid" };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);

        _filtro.OnAuthorization(_context);

        Assert.IsInstanceOfType(_context.Result, typeof(BadRequestObjectResult));
        var res = (BadRequestObjectResult)_context.Result!;
        Assert.AreEqual("Formato de token inválido", res.Value);
    }

    [TestMethod]
    public void OnAuthorization_GetServiceDevuelveNull_LanzaInvalidOperationException()
    {
        var headers = new HeaderDictionary { ["Authorization"] = Guid.NewGuid().ToString() };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);

        var sp = new Mock<IServiceProvider>(MockBehavior.Strict);
        sp.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(null);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(sp.Object);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _filtro.OnAuthorization(_context));
    }

    // === Token válido pero sesión inválida ===
    [TestMethod]
    public void OnAuthorization_TokenValido_SesionInvalida_Retorna401ConMensaje()
    {
        var token = Guid.NewGuid().ToString();
        var headers = new HeaderDictionary { ["Authorization"] = token };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);

        var sesionMock = new Mock<ISesionServicio>(MockBehavior.Strict);
        sesionMock.Setup(s => s.EsValida(It.IsAny<Guid>())).Returns(false);

        var sp = new Mock<IServiceProvider>(MockBehavior.Strict);
        sp.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(sesionMock.Object);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(sp.Object);

        _filtro.OnAuthorization(_context);

        Assert.IsInstanceOfType(_context.Result, typeof(UnauthorizedObjectResult));
        var res = (UnauthorizedObjectResult)_context.Result!;
        Assert.AreEqual("El token no corresponde a un usuario válido", res.Value);
    }

    // === Token válido y sesión válida (autorizado) ===
    [TestMethod]
    public void OnAuthorization_TokenValido_SesionValida_NoSeteaResultadoYLlamaEsValida()
    {
        var guid = Guid.NewGuid();
        var headers = new HeaderDictionary { ["Authorization"] = guid.ToString() };
        _httpContextMock.Setup(h => h.Request.Headers).Returns(headers);

        var sesionMock = new Mock<ISesionServicio>(MockBehavior.Strict);
        sesionMock.Setup(s => s.EsValida(guid)).Returns(true);

        var sp = new Mock<IServiceProvider>(MockBehavior.Strict);
        sp.Setup(s => s.GetService(typeof(ISesionServicio))).Returns(sesionMock.Object);
        _httpContextMock.SetupGet(h => h.RequestServices).Returns(sp.Object);

        _filtro.OnAuthorization(_context);

        Assert.IsNull(_context.Result, "Si la sesión es válida no debe setearse un resultado.");
        sesionMock.Verify(s => s.EsValida(guid), Times.Once);
    }
}
