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

    private string GetStatusCode(object? value)
    {
        return value.GetType().GetProperty("StatusCode").GetValue(value).ToString();
    }

    private string GetMessage(object? value)
    {
        return value.GetType().GetProperty("Message").GetValue(value).ToString();
    }
}
