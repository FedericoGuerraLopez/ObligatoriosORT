import { CanActivateFn } from '@angular/router';
import { inject } from '@angular/core';
import { Router } from '@angular/router';

export const visitanteGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);

  const token = localStorage.getItem('sessionString');
  const rolesString = localStorage.getItem('userRoles');

  if (!token || !rolesString) {
    console.log('Guard Visitante: No hay sesión activa, redirigiendo a /login');
    router.navigate(['/login']);
    return false;
  }

  try {
    const roles: string[] = JSON.parse(rolesString);
    const tieneRolVisitante = roles.some(rol => rol.toLowerCase() === 'visitante');

    if (tieneRolVisitante) {
      console.log('Guard Visitante: Usuario tiene rol de Visitante, permitiendo acceso a:', state.url);
      return true;
    } else {
      console.log('Guard Visitante: Usuario no tiene rol de Visitante, redirigiendo a /home');
      router.navigate(['/home']);
      return false;
    }
  } catch (error) {
    console.error('Guard Visitante: Error al parsear roles:', error);
    router.navigate(['/login']);
    return false;
  }
};