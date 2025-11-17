import { CanActivateFn } from '@angular/router';
import { inject } from '@angular/core';
import { Router } from '@angular/router';

export const administradorGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);

  const token = localStorage.getItem('sessionString');
  const rolesString = localStorage.getItem('userRoles');

  if (!token || !rolesString) {
    console.log('Guard Administrador: No hay sesión activa, redirigiendo a /login');
    router.navigate(['/login']);
    return false;
  }

  try {
    const roles: string[] = JSON.parse(rolesString);
    const tieneRolAdmin = roles.some(rol => rol.toLowerCase() === 'administrador');

    if (tieneRolAdmin) {
      console.log('Guard Administrador: Usuario tiene rol de Administrador, permitiendo acceso a:', state.url);
      return true;
    } else {
      console.log('Guard Administrador: Usuario no tiene rol de Administrador, redirigiendo a /home');
      router.navigate(['/home']);
      return false;
    }
  } catch (error) {
    console.error('Guard Administrador: Error al parsear roles:', error);
    router.navigate(['/login']);
    return false;
  }
};