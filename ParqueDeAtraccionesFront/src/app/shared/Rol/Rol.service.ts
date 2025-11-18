import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class RoleService {

  private obtenerRoles(): string[] {
    const rolesString = localStorage.getItem('userRoles');
    
    if (!rolesString) {
      return [];
    }

    try {
      const roles: string[] = JSON.parse(rolesString);
      return roles || [];
    } catch (error) {
      console.error('Error al parsear roles desde localStorage:', error);
      return [];
    }
  }

  esAdministrador(): boolean {
    const roles = this.obtenerRoles();
    return roles.some(rol => {
      const rolNormalizado = rol.toLowerCase().trim();
      return rolNormalizado === 'administrador' || 
             rolNormalizado === 'roladministrador' ||
             rolNormalizado.includes('administrador');
    });
  }

  esVisitante(): boolean {
    const roles = this.obtenerRoles();
    return roles.some(rol => {
      const rolNormalizado = rol.toLowerCase().trim();
      return rolNormalizado === 'visitante' || 
             rolNormalizado === 'rolvisitante' ||
             rolNormalizado.includes('visitante');
    });
  }

  esOperador(): boolean {
    const roles = this.obtenerRoles();
    return roles.some(rol => {
      const rolNormalizado = rol.toLowerCase().trim();
      return rolNormalizado === 'operador' || 
             rolNormalizado === 'operadordeatracciones' ||
             rolNormalizado === 'roloperadordeatracciones' ||
             rolNormalizado.includes('operador');
    });
  }

  esOperadorOAdministrador(): boolean {
    return this.esOperador() || this.esAdministrador();
  }

  esVisitanteOAdministrador(): boolean {
    return this.esVisitante() || this.esAdministrador();
  }

  tieneRol(nombreRol: string): boolean {
    const roles = this.obtenerRoles();
    const rolBuscado = nombreRol.toLowerCase().trim();
    
    return roles.some(rol => {
      const rolNormalizado = rol.toLowerCase().trim();
      return rolNormalizado === rolBuscado || 
             rolNormalizado === `rol${rolBuscado}` ||
             rolNormalizado.includes(rolBuscado);
    });
  }

  tieneTodosLosRoles(rolesRequeridos: string[]): boolean {
    return rolesRequeridos.every(rol => this.tieneRol(rol));
  }

  tieneAlgunRol(rolesRequeridos: string[]): boolean {
    return rolesRequeridos.some(rol => this.tieneRol(rol));
  }

  obtenerTodosLosRoles(): string[] {
    return this.obtenerRoles();
  }
  
  estaAutenticado(): boolean {
    const token = localStorage.getItem('sessionString');
    const roles = this.obtenerRoles();
    return token !== null && token.length > 0 && roles.length > 0;
  }
}