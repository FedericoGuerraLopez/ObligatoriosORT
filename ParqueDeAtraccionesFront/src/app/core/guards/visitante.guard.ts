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
    const tieneRolVisitante = roles.some(rol => {
      const rolNormalizado = rol.toLowerCase().trim();
      return rolNormalizado === 'visitante' || 
             rolNormalizado === 'rolvisitante' ||
             rolNormalizado.includes('visitante');
    });

    if (tieneRolVisitante) {
      return true;
    } else {
      router.navigate(['/home']);
      return false;
    }
  }catch (error) {
    router.navigate(['/login']);
    return false;
  }
};