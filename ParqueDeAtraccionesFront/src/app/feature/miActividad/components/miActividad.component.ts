import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavbarComponent } from '../../home/navegador/Navbar.component';
import { UsuarioService } from '../../../shared/usuario/servicios/usuario.servicio';

type SeccionActividad = 'tickets' | 'atracciones' | 'eventos';

interface Ticket {
  codigoQR: string;
  tipo: string;
  fechaVisita: string;
  eventoNombre?: string;
}

interface Atraccion {
  nombre: string;
  descripcion?: string;
  fechaVisita: string;
}

interface Evento {
  nombre: string;
  descripcion?: string;
  fechaHora: string;
}

@Component({
  selector: 'app-mi-actividad',
  standalone: true,
  imports: [CommonModule, NavbarComponent],
  templateUrl: './miActividad.component.html',
  styleUrls: ['./miActividad.component.css']
})
export class MiActividadComponent implements OnInit {
  seccionActiva = signal<SeccionActividad>('tickets');
  isLoading = signal<boolean>(false);
  error = signal<string | null>(null);
  tickets = signal<Ticket[]>([]);
  atracciones = signal<Atraccion[]>([]);
  eventos = signal<Evento[]>([]);

  constructor(private usuarioService: UsuarioService) {}

  ngOnInit(): void {
    this.cargarDatos();
  }

  cambiarSeccion(seccion: SeccionActividad): void {
    this.seccionActiva.set(seccion);
  }

  cargarDatos(): void {
    this.isLoading.set(true);
    this.error.set(null);

    const usuarioId = localStorage.getItem('usuarioId');
    
    if (!usuarioId) {
      this.error.set('No se pudo identificar al usuario');
      this.isLoading.set(false);
      return;
    }

    this.usuarioService.obtenerUsuarioPorId(usuarioId).subscribe({
      next: (usuario) => {
        console.log('Usuario obtenido para actividad:', usuario);
        
        // Por ahora inicializamos con datos mock
        this.tickets.set([
          {
            codigoQR: 'TICKET001',
            tipo: 'General',
            fechaVisita: '2025-11-15',
          },
          {
            codigoQR: 'TICKET002',
            tipo: 'Evento Especial',
            fechaVisita: '2025-11-20',
            eventoNombre: 'Halloween Especial'
          }
        ]);

        this.atracciones.set([
          {
            nombre: 'Montaña Rusa',
            descripcion: 'La atracción más emocionante del parque',
            fechaVisita: '2025-11-10'
          }
        ]);

        this.eventos.set([
          {
            nombre: 'Halloween Especial',
            descripcion: 'Evento temático de terror',
            fechaHora: '2025-11-20T18:00:00'
          }
        ]);

        this.isLoading.set(false);
      },
      error: (err) => {
        console.error('Error al cargar datos de actividad:', err);
        this.error.set('Error al cargar la información');
        this.isLoading.set(false);
      }
    });
  }

  formatearFecha(fecha: string): string {
    const date = new Date(fecha);
    return date.toLocaleDateString('es-ES', {
      day: '2-digit',
      month: 'long',
      year: 'numeric'
    });
  }

  formatearFechaHora(fechaHora: string): string {
    const date = new Date(fechaHora);
    return date.toLocaleString('es-ES', {
      day: '2-digit',
      month: 'long',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }
}