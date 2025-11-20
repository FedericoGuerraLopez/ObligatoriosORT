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
    private string mensajeExcepcion = null!;

    public FiltroExcepcionTest()
    {
        _attribute = new FiltroExcepcion();
    }

    [TestInitialize]
    public void Initialize()
    {
        var httpContext = new DefaultHttpContext();
        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
        mensajeExcepcion = "MensajeExcepcion";

        _context = new ExceptionContext(
            actionContext,
            []);
    }

    [TestMethod]
    public void OnException_WhenExceptionIsNotRegistered_ShouldResponseInternalError()
    {
        _context.Exception = new Exception("Not registered");
        _attribute.OnException(_context);

        IActionResult? respuesta = _context.Result;
        var respuestaConcreta = respuesta as ObjectResult;

        Assert.IsNotNull(respuesta);
        Assert.IsNotNull(respuestaConcreta);
        Assert.AreEqual((int)HttpStatusCode.InternalServerError, respuestaConcreta.StatusCode);
        Assert.AreEqual("500", GetStatusCode(respuestaConcreta.Value));
        Assert.AreEqual("Not registered", GetMessage(respuestaConcreta.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenArgumentException_ShouldResponseBadRequest()
    {
        _context.Exception = new ArgumentException(mensajeExcepcion);
        _attribute.OnException(_context);

        IActionResult? respuesta = _context.Result;
        var respuestaConcreta = respuesta as ObjectResult;

        Assert.IsNotNull(respuesta);
        Assert.IsNotNull(respuestaConcreta);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, respuestaConcreta.StatusCode);
        Assert.AreEqual("400", GetStatusCode(respuestaConcreta.Value));
        Assert.AreEqual(mensajeExcepcion, GetMessage(respuestaConcreta.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenInvalidOperationException_ShouldResponseConflict()
    {
        _context.Exception = new InvalidOperationException(mensajeExcepcion);
        _attribute.OnException(_context);

        IActionResult? respuesta = _context.Result;
        var respuestaConcreta = respuesta as ObjectResult;

        Assert.IsNotNull(respuesta);
        Assert.IsNotNull(respuestaConcreta);
        Assert.AreEqual((int)HttpStatusCode.Conflict, respuestaConcreta.StatusCode);
        Assert.AreEqual("409", GetStatusCode(respuestaConcreta.Value));
        Assert.AreEqual(mensajeExcepcion, GetMessage(respuestaConcreta.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenKeyNotFoundException_ShouldResponseNotFound()
    {
        _context.Exception = new KeyNotFoundException(mensajeExcepcion);
        _attribute.OnException(_context);

        IActionResult? respuesta = _context.Result;
        var respuestaConcreta = respuesta as ObjectResult;

        Assert.IsNotNull(respuesta);
        Assert.IsNotNull(respuestaConcreta);
        Assert.AreEqual((int)HttpStatusCode.NotFound, respuestaConcreta.StatusCode);
        Assert.AreEqual("404", GetStatusCode(respuestaConcreta.Value));
        Assert.AreEqual(mensajeExcepcion, GetMessage(respuestaConcreta.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenArgumentNullException_ShouldResponseBadRequest()
    {
        _context.Exception = new ArgumentNullException(mensajeExcepcion);
        _attribute.OnException(_context);

        IActionResult? respuesta = _context.Result;
        var respuestaConcreta = respuesta as ObjectResult;

        Assert.IsNotNull(respuesta);
        Assert.IsNotNull(respuestaConcreta);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, respuestaConcreta.StatusCode);
        Assert.AreEqual("400", GetStatusCode(respuestaConcreta.Value));
        Assert.AreEqual(new ArgumentNullException(mensajeExcepcion).Message, GetMessage(respuestaConcreta.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenArgumentOutOfRangeException_ShouldResponseBadRequest()
    {
        _context.Exception = new ArgumentOutOfRangeException(mensajeExcepcion);
        _attribute.OnException(_context);

        IActionResult? respuesta = _context.Result;
        var respuestaConcreta = respuesta as ObjectResult;

        Assert.IsNotNull(respuesta);
        Assert.IsNotNull(respuestaConcreta);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, respuestaConcreta.StatusCode);
        Assert.AreEqual("400", GetStatusCode(respuestaConcreta.Value));
        Assert.AreEqual(new ArgumentOutOfRangeException(mensajeExcepcion).Message, GetMessage(respuestaConcreta.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenInvalidCredentialException_ShouldResponseUnauthorized()
    {
        _context.Exception = new InvalidCredentialException("Credenciales inválidas");
        _attribute.OnException(_context);

        IActionResult? respuesta = _context.Result;
        var respuestaConcreta = respuesta as ObjectResult;

        Assert.IsNotNull(respuesta);
        Assert.IsNotNull(respuestaConcreta);
        Assert.AreEqual((int)HttpStatusCode.Unauthorized, respuestaConcreta.StatusCode);
        Assert.AreEqual("401", GetStatusCode(respuestaConcreta.Value));
        Assert.AreEqual("Credenciales inválidas", GetMessage(respuestaConcreta.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenUnauthorizedAccessException_ShouldResponseUnauthorized()
    {
        _context.Exception = new UnauthorizedAccessException("Sesión no encontrada para el token");
        _attribute.OnException(_context);

        IActionResult? respuesta = _context.Result;
        var respuestaConcreta = respuesta as ObjectResult;

        Assert.IsNotNull(respuesta);
        Assert.IsNotNull(respuestaConcreta);
        Assert.AreEqual((int)HttpStatusCode.Unauthorized, respuestaConcreta.StatusCode);
        Assert.AreEqual("401", GetStatusCode(respuestaConcreta.Value));
        Assert.AreEqual("Sesión no encontrada para el token", GetMessage(respuestaConcreta.Value));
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
