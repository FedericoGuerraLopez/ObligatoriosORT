using System.Data.Entity.Core.Objects;
using Microsoft.AspNetCore.Mvc.Filters;
using Servicios.Interfaces;

namespace ParqueDeAtracciones.WebApi.Filtros;

public class FiltroAutenticacion : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // 1. Obtener token del header
            var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

            if (string.IsNullOrEmpty(token))
            {
                context.Result = new ObjectResult("Se necesita el encabezado Authorization") { StatusCode = 401 };
                return;
            }

            // 2. Validar formato GUID
            if (!Guid.TryParse(token, out Guid tokenParseado))
            {
                context.Result = new ObjectResult("Formato de token inválido") { StatusCode = 400 };
                return;
            }

            // 3. Usar el servicio de sesión para validar
            var servicioSesion = ObtenerServicioSesion(context);
            bool esCorrecto = servicioSesion.EsValida(tokenParseado);

            if (!esCorrecto)
            {
                context.Result = new ObjectResult("El token no corresponde a un usuario válido") { StatusCode = 401 };
                return;
            }
        }

        private ISesionServicio ObtenerServicioSesion(AuthorizationFilterContext context)
        {
            var servicio = context.HttpContext.RequestServices.GetService(typeof(ISesionServicio)) as ISesionServicio;
            return servicio ?? throw new InvalidOperationException("No se pudo resolver ISesionServicio");
        }
    }
}
