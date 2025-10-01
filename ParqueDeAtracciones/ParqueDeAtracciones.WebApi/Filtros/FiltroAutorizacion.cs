using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Servicios.Interfaces;
using ObjectResult = System.Data.Entity.Core.Objects.ObjectResult;

namespace ParqueDeAtracciones.WebApi.Filtros;

public class FiltroAutorizacion : Attribute, IAuthorizationFilter
{
    private readonly Type[] _rolesPermitidos;

    public FiltroAutorizacion(params Type[] rolesPermitidos)
    {
        if (rolesPermitidos is null || rolesPermitidos.Length == 0)
        {
            throw new ArgumentException("Debe indicar al menos un rol permitido");
        }

        _rolesPermitidos = rolesPermitidos;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        // 1. Obtener token del header
        var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

        if (string.IsNullOrEmpty(token))
        {
            context.Result = new UnauthorizedObjectResult("Se necesita el encabezado Authorization");
            return;
        }

        // 2. Validar formato GUID
        if (!Guid.TryParse(token, out Guid tokenParseado))
        {
            context.Result = new BadRequestObjectResult("Formato de token inválido");
            return;
        }

        var servicioSesion = ObtenerServicioSesion(context);
        var rolUsuario = servicioSesion.ObtenerRolPorSession(tokenParseado);

        var autorizado = _rolesPermitidos.Any(r => r.Name == rolUsuario);

        if (!autorizado)
        {
            context.Result = new StatusCodeResult(403);
            return;
        }

        context.HttpContext.Items.Add("usuario", servicioSesion.ObtenerUsuarioIdPorToken(tokenParseado));
    }

    private ISesionServicio ObtenerServicioSesion(AuthorizationFilterContext context)
    {
        var servicio = context.HttpContext.RequestServices.GetService(typeof(ISesionServicio)) as ISesionServicio;
        return servicio ?? throw new InvalidOperationException("No se pudo resolver ISesionServicio");
    }
}
