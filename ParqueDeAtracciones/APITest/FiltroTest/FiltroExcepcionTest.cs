using System.Net;
using System.Security.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using ParqueDeAtracciones.WebApi.Filtros;

namespace APITest.FiltroTest;

[TestClass]
public class FiltroExcepcionTest
{
    private readonly FiltroExcepcion _attribute = null!;
    private ExceptionContext _context = null!;

    public FiltroExcepcionTest()
    {
        _attribute = new FiltroExcepcion();
    }

    [TestInitialize]
    public void Initialize()
    {
        // Usamos DefaultHttpContext para evitar problemas con MockBehavior.Strict
        var httpContext = new DefaultHttpContext();
        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());

        _context = new ExceptionContext(
            actionContext,
            []);
    }

    [TestMethod]
    public void OnException_WhenExceptionIsNotRegistered_ShouldResponseInternalError()
    {
        _context.Exception = new Exception("Not registered");
        _attribute.OnException(_context);

        IActionResult? response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.IsNotNull(response);
        Assert.IsNotNull(concreteResponse);
        Assert.AreEqual((int)HttpStatusCode.InternalServerError, concreteResponse!.StatusCode);
        Assert.AreEqual("500", GetStatusCode(concreteResponse.Value));
        Assert.AreEqual("Not registered", GetMessage(concreteResponse.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenArgumentException_ShouldResponseBadRequest()
    {
        _context.Exception = new ArgumentException("dummy");
        _attribute.OnException(_context);

        IActionResult? response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.IsNotNull(response);
        Assert.IsNotNull(concreteResponse);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, concreteResponse!.StatusCode);
        Assert.AreEqual("400", GetStatusCode(concreteResponse.Value));
        Assert.AreEqual("dummy", GetMessage(concreteResponse.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenInvalidOperationException_ShouldResponseConflict()
    {
        _context.Exception = new InvalidOperationException("dummy");
        _attribute.OnException(_context);

        IActionResult? response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.IsNotNull(response);
        Assert.IsNotNull(concreteResponse);
        Assert.AreEqual((int)HttpStatusCode.Conflict, concreteResponse!.StatusCode);
        Assert.AreEqual("409", GetStatusCode(concreteResponse.Value));
        Assert.AreEqual("dummy", GetMessage(concreteResponse.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenKeyNotFoundException_ShouldResponseNotFound()
    {
        _context.Exception = new KeyNotFoundException("dummy");
        _attribute.OnException(_context);

        IActionResult? response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.IsNotNull(response);
        Assert.IsNotNull(concreteResponse);
        Assert.AreEqual((int)HttpStatusCode.NotFound, concreteResponse!.StatusCode);
        Assert.AreEqual("404", GetStatusCode(concreteResponse.Value));
        Assert.AreEqual("dummy", GetMessage(concreteResponse.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenArgumentNullException_ShouldResponseBadRequest()
    {
        _context.Exception = new ArgumentNullException("dummy");
        _attribute.OnException(_context);

        IActionResult? response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.IsNotNull(response);
        Assert.IsNotNull(concreteResponse);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, concreteResponse!.StatusCode);
        Assert.AreEqual("400", GetStatusCode(concreteResponse.Value));
        Assert.AreEqual(new ArgumentNullException("dummy").Message, GetMessage(concreteResponse.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenArgumentOutOfRangeException_ShouldResponseBadRequest()
    {
        _context.Exception = new ArgumentOutOfRangeException("dummy");
        _attribute.OnException(_context);

        IActionResult? response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.IsNotNull(response);
        Assert.IsNotNull(concreteResponse);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, concreteResponse!.StatusCode);
        Assert.AreEqual("400", GetStatusCode(concreteResponse.Value));
        Assert.AreEqual(new ArgumentOutOfRangeException("dummy").Message, GetMessage(concreteResponse.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenInvalidCredentialException_ShouldResponseUnauthorized()
    {
        _context.Exception = new InvalidCredentialException("Credenciales inválidas");
        _attribute.OnException(_context);

        IActionResult? response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.IsNotNull(response);
        Assert.IsNotNull(concreteResponse);
        Assert.AreEqual((int)HttpStatusCode.Unauthorized, concreteResponse!.StatusCode);
        Assert.AreEqual("401", GetStatusCode(concreteResponse.Value));
        Assert.AreEqual("Credenciales inválidas", GetMessage(concreteResponse.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenUnauthorizedAccessException_ShouldResponseUnauthorized()
    {
        _context.Exception = new UnauthorizedAccessException("Sesión no encontrada para el token");
        _attribute.OnException(_context);

        IActionResult? response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.IsNotNull(response);
        Assert.IsNotNull(concreteResponse);
        Assert.AreEqual((int)HttpStatusCode.Unauthorized, concreteResponse!.StatusCode);
        Assert.AreEqual("401", GetStatusCode(concreteResponse.Value));
        Assert.AreEqual("Sesión no encontrada para el token", GetMessage(concreteResponse.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    private static string GetStatusCode(object? value)
    {
        return value!.GetType().GetProperty("StatusCode")!.GetValue(value)!.ToString()!;
    }

    private static string GetMessage(object? value)
    {
        return value!.GetType().GetProperty("Message")!.GetValue(value)!.ToString()!;
    }

    [TestMethod]
    public void OnException_CuandoLaExcepcionEsRegistrada_SeteaExceptionHandledTrue()
    {
        _context.Exception = new ArgumentException("Test");
        _attribute.OnException(_context);
        Assert.IsTrue(_context.ExceptionHandled);
        Assert.IsNotNull(_context.Result);
    }

    [TestMethod]
    public void OnException_WhenExceptionIsNotRegistered_ShouldSetExceptionHandledTrue()
    {
        _context.Exception = new NotImplementedException("Test");
        _attribute.OnException(_context);
        Assert.IsTrue(_context.ExceptionHandled);
        Assert.IsNotNull(_context.Result);
    }
}
