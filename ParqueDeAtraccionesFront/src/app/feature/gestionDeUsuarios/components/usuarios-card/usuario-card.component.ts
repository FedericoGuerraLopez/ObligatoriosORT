import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Usuario } from '../../../../shared/usuario/models/usuario.models';

@Component({
  selector: 'app-usuario-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './usuario-card.component.html',
  styleUrl: './usuario-card.component.css'
})
export class UsuarioCardComponent {
  @Input({ required: true }) usuario!: Usuario;

  getRolBadgeClassByName(rolNombre: string): string {
    const rolLower = rolNombre.toLowerCase();
    
    if (rolLower.includes('visitante')) {
      return 'badge-visitante';
    } else if (rolLower.includes('administrador')) {
      return 'badge-admin';
    } else if (rolLower.includes('operador')) {
      return 'badge-operador';
    }
    
    return 'badge-default';
  }

  getRolIconByName(rolNombre: string): string {
    const rolLower = rolNombre.toLowerCase();
    
    if (rolLower.includes('visitante')) {
      return 'bi-ticket-perforated';
    } else if (rolLower.includes('administrador')) {
      return 'bi-shield-check';
    } else if (rolLower.includes('operador')) {
      return 'bi-gear';
    }
    
    return 'bi-person';
  }

  getRolBadgeClass(): string {
    if (!this.usuario.rol) return 'badge-default';
    
    const rolLower = this.usuario.rol.toLowerCase();
    
    if (rolLower.includes('visitante')) {
      return 'badge-visitante';
    } else if (rolLower.includes('administrador')) {
      return 'badge-admin';
    } else if (rolLower.includes('operador')) {
      return 'badge-operador';
    }
    
    return 'badge-default';
  }

  getRolIcon(): string {
    if (!this.usuario.rol) return 'bi-person';
    
    const rolLower = this.usuario.rol.toLowerCase();
    
    if (rolLower.includes('visitante')) {
      return 'bi-ticket-perforated';
    } else if (rolLower.includes('administrador')) {
      return 'bi-shield-check';
    } else if (rolLower.includes('operador')) {
      return 'bi-gear';
    }
    
    return 'bi-person';
  }

  getMembershipBadgeClass(): string {
    if (!this.usuario.membership) return 'membership-basic';
    
    const membershipLower = this.usuario.membership.toLowerCase();
    const normalized = this.normalizarTexto(membershipLower);
    
    if (normalized === 'estandar' || normalized === 'basic' || normalized === 'basica') {
      return 'membership-estandar';
    } else if (normalized === 'premium') {
      return 'membership-premium';
    } else if (normalized === 'vip') {
      return 'membership-vip';
    }
    
    return 'membership-basic';
  }

  getMembershipIcon(): string {
    if (!this.usuario.membership) return 'bi-star';
    
    const membershipLower = this.usuario.membership.toLowerCase();
    const normalized = this.normalizarTexto(membershipLower);
    
    if (normalized === 'estandar' || normalized === 'basic' || normalized === 'basica') {
      return 'bi-star';
    } else if (normalized === 'premium') {
      return 'bi-star-fill';
    } else if (normalized === 'vip') {
      return 'bi-gem';
    }
    
    return 'bi-star';
  }

  private normalizarTexto(texto: string): string {
    return texto
      .toLowerCase()
      .normalize('NFD')
      .replace(/[\u0300-\u036f]/g, '');
  }
}