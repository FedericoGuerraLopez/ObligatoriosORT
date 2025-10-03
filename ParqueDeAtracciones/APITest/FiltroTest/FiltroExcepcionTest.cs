using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Moq;
using ParqueDeAtracciones.WebApi.Filtros;
using RouteData = Microsoft.AspNetCore.Routing.RouteData;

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
        _context = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>(MockBehavior.Strict).Object,
                new RouteData(),
                new ActionDescriptor()),
            new List<IFilterMetadata>
            {
                Capacity = 0
            });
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
        Assert.AreEqual((int)HttpStatusCode.InternalServerError, concreteResponse.StatusCode);
        Assert.AreEqual("500", GetStatusCode(concreteResponse.Value));
        Assert.AreEqual("An unexpected error occurred", GetMessage(concreteResponse.Value));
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
        Assert.AreEqual("There was a problem with the provided arguments", GetMessage(concreteResponse.Value));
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
        Assert.AreEqual("The operation is not valid", GetMessage(concreteResponse.Value));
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
        Assert.AreEqual("The specified resource was not found", GetMessage(concreteResponse.Value));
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
        Assert.AreEqual("A required argument was null or missing", GetMessage(concreteResponse.Value));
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
        Assert.AreEqual("An argument was out of range", GetMessage(concreteResponse.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenInvalidCredentialException_ShouldResponseUnauthorized()
    {
        _context.Exception = new System.Security.Authentication.InvalidCredentialException("Credenciales inválidas");
        _attribute.OnException(_context);

        IActionResult? response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.IsNotNull(response);
        Assert.IsNotNull(concreteResponse);
        Assert.AreEqual((int)HttpStatusCode.Unauthorized, concreteResponse!.StatusCode);
        Assert.AreEqual("401", GetStatusCode(concreteResponse.Value));
        Assert.AreEqual("Invalid credentials", GetMessage(concreteResponse.Value));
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
        Assert.AreEqual("Unauthorized access", GetMessage(concreteResponse.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WhenDbUpdateException_ShouldResponseInternalErrorWithDbMessage()
    {
        _context.Exception = new Microsoft.EntityFrameworkCore.DbUpdateException("DB error");
        _attribute.OnException(_context);

        IActionResult? response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.IsNotNull(response);
        Assert.IsNotNull(concreteResponse);
        Assert.AreEqual((int)HttpStatusCode.InternalServerError, concreteResponse!.StatusCode);
        Assert.AreEqual("500", GetStatusCode(concreteResponse.Value));
        Assert.AreEqual("Database update failed", GetMessage(concreteResponse.Value));
        Assert.IsTrue(_context.ExceptionHandled);
    }

    private string GetStatusCode(object? value)
    {
        return value.GetType().GetProperty("StatusCode").GetValue(value).ToString();
    }

    private string GetMessage(object? value)
    {
        return value.GetType().GetProperty("Message").GetValue(value).ToString();
    }
}
