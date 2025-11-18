import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../auth/services/auth.service';
import { UsuarioService } from '../../shared/usuario/servicios/usuario.servicio';
import { Usuario } from '../../shared/usuario/models/usuario.models';
import { PuntuacionHistorialListComponent } from '../puntuacion-historial/components/puntuacion-historial-list/puntuacion-historial-list.component';
import { RoleService } from '../../shared/Rol/Rol.service';

@Component({
  selector: 'app-perfil',
  standalone: true,
  imports: [CommonModule, RouterLink, PuntuacionHistorialListComponent],
  templateUrl: './perfil.component.html',
  styleUrls: ['./perfil.component.css']
})
export class PerfilComponent implements OnInit {
  usuario = signal<Usuario | null>(null);
  isLoading = signal<boolean>(true);
  error = signal<string | null>(null);
  esVisitante = signal<boolean>(false);

  constructor(
    private authService: AuthService,
    private usuarioService: UsuarioService,
    private router: Router,
    private roleService: RoleService
  ) {}

  ngOnInit(): void {
    this.verificarRolVisitante();
    this.cargarDatosUsuario();
  }

  private verificarRolVisitante(): void {
    this.esVisitante.set(this.roleService.esVisitante());
  }

  cargarDatosUsuario(): void {
    const usuarioId = localStorage.getItem('usuarioId');
    
    if (!usuarioId) {
      console.error('No se encontró el ID del usuario en localStorage');
      this.error.set('No se pudo cargar la información del usuario');
      this.isLoading.set(false);
      return;
    }

    this.usuarioService.obtenerUsuarioPorId(usuarioId).subscribe({
      next: (usuario) => {
        console.log('Datos del usuario obtenidos:', usuario);
        this.usuario.set(usuario);
        this.isLoading.set(false);
      },
      error: (err) => {
        console.error('Error al obtener datos del usuario:', err);
        this.error.set('Error al cargar los datos del perfil');
        this.isLoading.set(false);
      }
    });
  }

  async logout(): Promise<void> {
    const confirmar = confirm('¿Estás seguro que deseas cerrar sesión?');
    
    if (confirmar) {
      this.authService.logout();
      await this.router.navigate(['/login']);
      window.location.reload();
    }
  }

  getInitials(): string {
    const user = this.usuario();
    if (!user) return '??';
    
    const inicial1 = user.nombre?.charAt(0).toUpperCase() || '?';
    const inicial2 = user.apellido?.charAt(0).toUpperCase() || '?';
    return `${inicial1}${inicial2}`;
  }

  calcularEdad(): number | null {
    const user = this.usuario();
    if (!user || !user.fechaNacimiento) return null;
    
    const hoy = new Date();
    const nacimiento = new Date(user.fechaNacimiento);
    let edad = hoy.getFullYear() - nacimiento.getFullYear();
    const mes = hoy.getMonth() - nacimiento.getMonth();
    
    if (mes < 0 || (mes === 0 && hoy.getDate() < nacimiento.getDate())) {
      edad--;
    }
    
    return edad;
  }

  formatFechaNacimiento(): string {
    const user = this.usuario();
    if (!user || !user.fechaNacimiento) return '';
    
    const fecha = new Date(user.fechaNacimiento);
    const dia = fecha.getDate().toString().padStart(2, '0');
    const mes = (fecha.getMonth() + 1).toString().padStart(2, '0');
    const anio = fecha.getFullYear();
    
    return `${dia}/${mes}/${anio}`;
  }
}
