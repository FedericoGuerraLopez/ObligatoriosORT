import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { UsuarioCardComponent } from '../usuarios-card/usuario-card.component';
import { UsuarioService } from '../../../../shared/usuario/servicios/usuario.servicio';
import { Usuario } from '../../../../shared/usuario/models/usuario.models';
import { NavbarComponent } from '../../../home/navegador/Navbar.component';

@Component({
  selector: 'app-usuarios-list',
  standalone: true,
  imports: [CommonModule, RouterModule, NavbarComponent, UsuarioCardComponent],
  templateUrl: './usuario-list.component.html',
  styleUrl: './usuario-list.component.css'
})
export class UsuariosListComponent implements OnInit {
  usuarios = signal<Usuario[]>([]);
  loading = signal<boolean>(true);
  error = signal<string | null>(null);

  private usuarioService = UsuarioService.inject();

  ngOnInit(): void {
    this.cargarUsuarios();
  }

  cargarUsuarios(): void {
    this.loading.set(true);
    this.error.set(null);

    this.usuarioService.obtenerUsuarios().subscribe({
      next: (usuarios) => {
        this.usuarios.set(usuarios);
        this.loading.set(false);
        console.log('Usuarios cargados:', usuarios);
      },
      error: (err) => {
        console.error('Error al cargar usuarios:', err);
        this.error.set('No se pudieron cargar los usuarios. Por favor, intenta de nuevo.');
        this.loading.set(false);
        
      }
    });
  }

  contarVisitantes(): number {
    return this.usuarios().filter(u => 
      u.rol && u.rol.toLowerCase().includes('visitante')
    ).length;
  }

  contarAdministradores(): number {
    return this.usuarios().filter(u => 
      u.rol && u.rol.toLowerCase().includes('administrador')
    ).length;
  }

  contarOperadores(): number {
    return this.usuarios().filter(u => 
      u.rol && u.rol.toLowerCase().includes('operador')
    ).length;
  }
}