import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavbarComponent } from '../../home/navegador/Navbar.component';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../shared/enviroment';
import { UsuarioResponse } from '../../../shared/usuario/models/usuario.models';
import { UsuarioService } from '../../../shared/usuario/servicios/usuario.servicio';

type SeccionActividad = 'tickets' | 'atracciones' | 'eventos';

interface EventoInfo {
  id: string;
  nombre: string;
  fechaHora: string;
  aforo: number;
  costoAdicional: number;
}

interface Ticket {
  codigoQR: string;
  tipo: string;
  fechaVisita: string;
  eventoNombre?: string;
}

interface TicketDetallado {
  codigoQR: string;
  tipo: string;
  fechaVisita: string;
  evento?: EventoInfo;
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

interface AtraccionEvento {
  id: string;
  nombre: string;
  descripcion: string;
  tipoAtraccion: string;
  capacidadMax: number;
  edadMinima: number;
  alturaMinima: number;
  duracionMinutos: number;
  mantenimientoActivo: boolean;
}

interface VisitaData {
  atraccionNombre?: string;
  nombre?: string;
  descripcion?: string;
  fechaHora?: string;
  fecha?: string;
}

interface RolData {
  visita?: VisitaData[];
}

interface EventoBackend {
  id: string;
  nombre: string;
  fechaHora: string;
  aforo: number;
  costoAdicional: number;
  atracciones: AtraccionEvento[];
}

interface TicketResponseBackend {
  codigoQR?: string;
  tipo: string;
  fecha: string;
  evento: EventoBackend | null;
}

interface UsuarioResponseBackend {
  nombre: string;
  apellido: string;
  email: string;
  roles: RolData[];
  tickets: TicketResponseBackend[];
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
  tickets = signal<TicketDetallado[]>([]);
  atracciones = signal<Atraccion[]>([]);
  eventos = signal<Evento[]>([]);

  constructor(private http: HttpClient) {}
  private usuarioService = inject(UsuarioService);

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

    const apiUrlUsuario = `${environment.apiUrl}/usuarios/${usuarioId}`;
    
    this.http.get<UsuarioResponse>(apiUrlUsuario).subscribe({
      next: (usuarioResponse) => {
        console.log('UsuarioResponse completo (RAW):', usuarioResponse);
        
        if (usuarioResponse.tickets && Array.isArray(usuarioResponse.tickets)) {
          const ticketsProcesados: Ticket[] = usuarioResponse.tickets.map((ticket) => ({
            codigoQR: ticket.codigoQR || 'Sin código QR',
            tipo: 'General',
            fechaVisita: new Date().toISOString(),
          }));
          this.tickets.set(ticketsProcesados);
          console.log('Tickets procesados:', ticketsProcesados);
        } else {
          this.tickets.set([]);
        }

        this.eventos.set([]);
        this.cargarVisitas(usuarioId);
      },
      error: (err) => {
        console.error('Error al cargar datos de usuario:', err);
        this.error.set('Error al cargar la información del usuario');
        this.isLoading.set(false);
      }
    });
  }


  private cargarVisitas(usuarioId: string): void {
    const apiUrlVisitas = `${environment.apiUrl}/usuarios/${usuarioId}/visitas`;
    
    interface VisitaBackend {
      visitaId: string;
      usuarioId: string;
      atraccionId: string;
      fechaVisita: string;
      salio: boolean;
    }
    
    this.http.get<VisitaBackend[]>(apiUrlVisitas).subscribe({
      next: (visitas) => {
        console.log('Visitas recibidas del backend:', visitas);
        
        if (!visitas || visitas.length === 0) {
          this.atracciones.set([]);
          this.isLoading.set(false);
          return;
        }

        const atraccionesPromises = visitas.map(visita => {
          const apiUrlAtraccion = `${environment.apiUrl}/atracciones/${visita.atraccionId}`;
          return this.http.get<{ nombre: string; descripcion: string }>(apiUrlAtraccion).toPromise();
        });

        Promise.all(atraccionesPromises).then(atracciones => {
          const atraccionesVisitadas: Atraccion[] = visitas.map((visita, index) => ({
            nombre: atracciones[index]?.nombre || 'Atracción desconocida',
            descripcion: atracciones[index]?.descripcion,
            fechaVisita: visita.fechaVisita
          }));
          
          this.atracciones.set(atraccionesVisitadas);
          console.log('Atracciones visitadas procesadas:', atraccionesVisitadas);
          this.isLoading.set(false);
        }).catch(err => {
          console.error('Error al obtener detalles de atracciones:', err);
          const atraccionesVisitadas: Atraccion[] = visitas.map(visita => ({
            nombre: 'Atracción desconocida',
            fechaVisita: visita.fechaVisita
          }));
          this.atracciones.set(atraccionesVisitadas);
          this.isLoading.set(false);
        });
      },
      error: (err) => {
        console.error('Error al cargar visitas:', err);
        this.atracciones.set([]);
        this.isLoading.set(false);
      }
    });
  }

  formatearFecha(fecha: string): string {
    try {
      const date = new Date(fecha);
      if (isNaN(date.getTime())) {
        return 'Fecha no disponible';
      }
      return date.toLocaleDateString('es-ES', {
        day: '2-digit',
        month: 'long',
        year: 'numeric'
      });
    } catch {
      return 'Fecha no disponible';
    }
  }

  formatearFechaHora(fechaHora: string): string {
    try {
      const date = new Date(fechaHora);
      if (isNaN(date.getTime())) {
        return 'Fecha no disponible';
      }
      return date.toLocaleString('es-ES', {
        day: '2-digit',
        month: 'long',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
      });
    } catch {
      return 'Fecha no disponible';
    }
  }

  getTipoLabel(tipo: string): string {
    const tipoNormalizado = tipo?.toLowerCase().trim() || '';
    
    if (tipoNormalizado === 'evento' || tipoNormalizado.includes('evento')) {
      return 'Evento Especial';
    }
    return 'General';
  }

  getTipoBadgeClass(tipo: string): string {
    const tipoNormalizado = tipo?.toLowerCase().trim() || '';
    
    if (tipoNormalizado === 'evento' || tipoNormalizado.includes('evento')) {
      return 'bg-warning text-dark';
    }
    return 'bg-primary';
  }
}