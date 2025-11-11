import { CanActivateFn } from '@angular/router';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../feature/auth/services/auth.service';

/**
 * Guard que protege rutas que requieren autenticación
 * Siguiendo el patrón funcional del profesor
 */
export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const isAuthenticated = authService.isUserLogged();

  if (isAuthenticated) {
    console.log('Guard: Usuario autenticado, permitiendo acceso a:', state.url);
    return true;
  } else {
    console.log('Guard: Usuario no autenticado, redirigiendo a /login');
    router.navigate(['/login']);
    return false;
  }
};