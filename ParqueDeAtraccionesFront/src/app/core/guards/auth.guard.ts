import { CanActivateFn } from '@angular/router';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../feature/autenticacion/servicios/auth.service';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const isAuthenticated = authService.isUserLogged();

  if (isAuthenticated) {
    return true;
  } 
  else {
    router.navigate(['/login']);
    return false;
  }
};