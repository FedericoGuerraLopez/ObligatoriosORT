import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../auth/services/auth.service';

interface UserProfile {
  email: string;
  nombre: string;
  apellido: string;
  fechaNacimiento?: string;
}

@Component({
  selector: 'app-perfil',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './perfil.component.html',
  styleUrls: ['./perfil.component.css']
})
export class PerfilComponent implements OnInit {
  usuario: UserProfile = {
    email: '',
    nombre: '',
    apellido: '',
    fechaNacimiento: ''
  };

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.cargarDatosUsuario();
  }

  cargarDatosUsuario(): void {
    const email = localStorage.getItem('userEmail') || 'gonzalosoba2004@gmail.com';
    const fullName = localStorage.getItem('userName') || 'Gonzalo Soba';
    const [nombre, ...apellidoArr] = fullName.split(' ');
    
    this.usuario = {
      email: email,
      nombre: nombre || 'Usuario',
      apellido: apellidoArr.join(' ') || 'Invitado',
      fechaNacimiento: localStorage.getItem('userBirthDate') || undefined
    };
  }

  async logout(): Promise<void> {
    const confirmar = confirm('¿Estás seguro que deseas cerrar sesión?');
    
    if (confirmar) {
      this.authService.logout();
      await this.router.navigate(['/login']);
    }
  }

  getInitials(): string {
    const inicial1 = this.usuario.nombre.charAt(0).toUpperCase();
    const inicial2 = this.usuario.apellido.charAt(0).toUpperCase();
    return `${inicial1}${inicial2}`;
  }

  calcularEdad(): number | null {
    if (!this.usuario.fechaNacimiento) return null;
    
    const hoy = new Date();
    const nacimiento = new Date(this.usuario.fechaNacimiento);
    let edad = hoy.getFullYear() - nacimiento.getFullYear();
    const mes = hoy.getMonth() - nacimiento.getMonth();
    
    if (mes < 0 || (mes === 0 && hoy.getDate() < nacimiento.getDate())) {
      edad--;
    }
    
    return edad;
  }
}