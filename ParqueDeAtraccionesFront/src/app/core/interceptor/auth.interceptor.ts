import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../../feature/auth/services/auth.service';


export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();
  
  if (token) {
    const clonedRequest = req.clone({
      setHeaders: {
        Authorization: token
      }
    });
    
    console.log('Interceptor: Agregando token a petición:', req.url);
    return next(clonedRequest);
  }
  
  console.log('Interceptor: No hay token disponible para:', req.url);
  return next(req);
};