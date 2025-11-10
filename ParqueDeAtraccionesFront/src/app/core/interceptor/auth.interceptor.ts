import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../../feature/auth/services/auth.service';

/**
 * Interceptor HTTP que agrega el token a todas las peticiones
 * El backend espera el GUID directamente en el header Authorization, sin prefijo "Bearer"
 */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();
  
  // Si existe token, clonar la petición y agregar el header Authorization
  // El backend espera el GUID directamente, sin prefijo "Bearer"
  if (token) {
    const clonedRequest = req.clone({
      setHeaders: {
        Authorization: token
      }
    });
    
    console.log('Interceptor: Agregando token a petición:', req.url);
    return next(clonedRequest);
  }
  
  // Si no hay token, continuar con la petición original
  console.log('Interceptor: No hay token disponible para:', req.url);
  return next(req);
};