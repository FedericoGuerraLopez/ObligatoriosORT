using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Filtros;

public class FiltroAutenticacion : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

        if(string.IsNullOrEmpty(token))
        {
            context.Result = new UnauthorizedObjectResult("Se necesita el encabezado Authorization");
            return;
        }

        if(!Guid.TryParse(token, out Guid tokenParseado))
        {
            context.Result = new BadRequestObjectResult("Formato de token inválido");
            return;
        }

        ISesionServicio servicioSesion = ObtenerServicioSesion(context);
        var esCorrecto = servicioSesion.EsValida(tokenParseado);

        if(!esCorrecto)
        {
            context.Result = new UnauthorizedObjectResult("El token no corresponde a un usuario válido");
        }
    }

    private ISesionServicio ObtenerServicioSesion(AuthorizationFilterContext context)
    {
        var servicio = context.HttpContext.RequestServices.GetService(typeof(ISesionServicio)) as ISesionServicio;
        return servicio ?? throw new InvalidOperationException("No se pudo resolver ISesionServicio");
    }
}
