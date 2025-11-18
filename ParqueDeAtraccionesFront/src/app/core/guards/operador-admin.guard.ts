import { CanActivateFn } from '@angular/router';
import { inject } from '@angular/core';
import { Router } from '@angular/router';

export const operadorOAdminGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);

  const token = localStorage.getItem('sessionString');
  const rolesString = localStorage.getItem('userRoles');

  if (!token || !rolesString) {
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
    
    const tieneRolAdmin = roles.some(rol => {
    const rolNormalizado = rol.toLowerCase().trim();
    return  rolNormalizado === 'administrador' || 
            rolNormalizado === 'roladministrador' ||
            rolNormalizado.includes('administrador');
    });

    if (tieneRolOperador || tieneRolAdmin) {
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