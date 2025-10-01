using System.Data.Entity.Core.Objects;
using Microsoft.AspNetCore.Mvc.Filters;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Filtros;

public class FiltroAutorizacion : Attribute, IAuthorizationFilter
{
    private readonly Type[] _rolesPermitidos;

    public FiltroAutorizacion(params Type[] rolesPermitidos)
    {
        if (rolesPermitidos is null || rolesPermitidos.Length == 0)
            throw new ArgumentException("Debe indicar al menos un rol permitido");

        _rolesPermitidos = rolesPermitidos;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        // 1. Obtener token del header
        var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

        if (string.IsNullOrEmpty(token) || !Guid.TryParse(token, out Guid tokenParseado))
        {
            context.Result = new ObjectResult("Token inválido") { StatusCode = 401 };
            return;
        }

        // 2. Obtener el servicio de sesión
        var servicioSesion = ObtenerServicioSesion(context);
        var rolUsuario = servicioSesion.ObtenerRolPorSession(tokenParseado);

        // 3. Comparar con los roles permitidos
        var autorizado = _rolesPermitidos.Any(r => r.Name == rolUsuario);

        if (!autorizado)
        {
            context.Result = new ObjectResult("Acceso denegado: rol no autorizado") { StatusCode = 403 };
        }
    }

    private ISesionServicio ObtenerServicioSesion(AuthorizationFilterContext context)
    {
        var servicio = context.HttpContext.RequestServices.GetService(typeof(ISesionServicio)) as ISesionServicio;
        return servicio ?? throw new InvalidOperationException("No se pudo resolver ISesionServicio");
    }
}
