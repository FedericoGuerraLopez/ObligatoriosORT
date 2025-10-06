using System.Net;
using System.Security.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ParqueDeAtracciones.WebApi.Filtros;

public class FiltroExcepcion : IExceptionFilter
{
    private readonly Dictionary<Type, IActionResult> _errors = new()
    {
        {
            typeof(ArgumentException),
            new ObjectResult(new { Message = "There was a problem with the provided arguments", StatusCode = 400 })
            {
                StatusCode = (int)HttpStatusCode.BadRequest
            }
        },
        {
            typeof(InvalidOperationException),
            new ObjectResult(new { Message = "The operation is not valid", StatusCode = 409 })
            {
                StatusCode = (int)HttpStatusCode.Conflict
            }
        },
        {
            typeof(KeyNotFoundException),
            new ObjectResult(new { Message = "The specified resource was not found", StatusCode = 404 })
            {
                StatusCode = (int)HttpStatusCode.NotFound
            }
        },
        {
            typeof(ArgumentNullException),
            new ObjectResult(new { Message = "A required argument was null or missing", StatusCode = 400 })
            {
                StatusCode = (int)HttpStatusCode.BadRequest
            }
        },
        {
            typeof(ArgumentOutOfRangeException),
            new ObjectResult(new { Message = "An argument was out of range", StatusCode = 400 })
            {
                StatusCode = (int)HttpStatusCode.BadRequest
            }
        },
        {
            typeof(InvalidCredentialException),
            new ObjectResult(new { Message = "Invalid credentials", StatusCode = 401 })
            {
                StatusCode = (int)HttpStatusCode.Unauthorized
            }
        },
        {
            typeof(UnauthorizedAccessException),
            new ObjectResult(new { Message = "Unauthorized access", StatusCode = 401 })
            {
                StatusCode = (int)HttpStatusCode.Unauthorized
            }
        }
    };

    public void OnException(ExceptionContext context)
    {
        if (_errors.TryGetValue(context.Exception.GetType(), out IActionResult? result))
        {
            // Clonar el resultado pero reemplazando el mensaje con el de la excepciÃ³n real
            var statusCode = (result as ObjectResult)?.StatusCode ?? (int)HttpStatusCode.InternalServerError;
            context.Result = new ObjectResult(new
            {
                Message = context.Exception.Message, // mensaje real
                StatusCode = statusCode
            })
            {
                StatusCode = statusCode
            };
            context.ExceptionHandled = true;
        }
        else
        {
            context.Result = new ObjectResult(new
            {
                Message = context.Exception.Message, // usa el mensaje real incluso para las no registradas
                StatusCode = (int)HttpStatusCode.InternalServerError
            })
            {
                StatusCode = (int)HttpStatusCode.InternalServerError
            };
            context.ExceptionHandled = true;
        }
    }
}
