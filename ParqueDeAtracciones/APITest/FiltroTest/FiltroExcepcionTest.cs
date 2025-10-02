using System.Net;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Moq;

namespace APITest.FiltroTest;

public class FiltroExcepcionTest
{
    private ExceptionContext _context;
    private FiltroExcepcion _attribute;

    public FiltroExcepcionTest()
    {
        _attribute = new ExceptionFilter();
    }

    [TestInitialize]
    public void Initialize()
    {
        _context = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>(MockBehavior.Strict).Object,
                new RouteData(),
                new ActionDescriptor()),
            new List<IFilterMetadata>());
    }

    [TestMethod]
    public void OnException_WhenExceptionIsNotRegistered_ShouldResponseInternalError()
    {
        _context.Exception = new Exception("Not registered");
        _attribute.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.IsNotNull(response);
        Assert.IsNotNull(concreteResponse);
        Assert.AreEqual((int)HttpStatusCode.InternalServerError, concreteResponse.StatusCode);
        Assert.AreEqual("500", GetStatusCode(concreteResponse.Value));
        Assert.AreEqual("An unexpected error occurred", GetMessage(concreteResponse.Value));
    }

    private string GetStatusCode(object value) =>
        value.GetType().GetProperty("StatusCode").GetValue(value).ToString();

    private string GetMessage(object value) =>
        value.GetType().GetProperty("Message").GetValue(value).ToString();

}
}
