import { CanActivateFn } from '@angular/router';
import { inject } from '@angular/core';
import { Router } from '@angular/router';

export const operadorGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);

  const token = localStorage.getItem('sessionString');
  const rolesString = localStorage.getItem('userRoles');

  if (!token || !rolesString) {
    console.log('Guard Operador: No hay sesión activa, redirigiendo a /login');
    router.navigate(['/login']);
    return false;
  }

  try {
    const roles: string[] = JSON.parse(rolesString);
    const tieneRolOperador = roles.some(rol => {
      const rolNormalizado = rol.toLowerCase().trim();
      return rolNormalizado === 'operador' || 
             rolNormalizado === 'operadordeatracciones' ||
             rolNormalizado === 'roloperadordeatracciones' ||
             rolNormalizado.includes('operador');
    });

    if (tieneRolOperador) {
      return true;
    } 
    else {
      router.navigate(['/home']);
      return false;
    }
  } catch (error) {
    router.navigate(['/login']);
    return false;
  }
};