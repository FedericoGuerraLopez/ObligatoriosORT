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
    const tieneRolOperador = roles.some(rol => rol.toLowerCase() === 'operadordeatracciones');

    if (tieneRolOperador) {
      console.log('Guard Operador: Usuario tiene rol de Operador de Atracciones, permitiendo acceso a:', state.url);
      return true;
    } else {
      console.log('Guard Operador: Usuario no tiene rol de Operador de Atracciones, redirigiendo a /home');
      router.navigate(['/home']);
      return false;
    }
  } catch (error) {
    console.error('Guard Operador: Error al parsear roles:', error);
    router.navigate(['/login']);
    return false;
  }
};