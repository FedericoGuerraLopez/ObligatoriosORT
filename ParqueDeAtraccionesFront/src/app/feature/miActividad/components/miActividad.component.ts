import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavbarComponent } from '../../home/navegador/Navbar.component';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../shared/enviroment';

type SeccionActividad = 'tickets' | 'atracciones' | 'eventos';

interface EventoInfo {
  id: string;
  nombre: string;
  fechaHora: string;
  aforo: number;
  costoAdicional: number;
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

    const apiUrl = `${environment.apiUrl}/usuarios/${usuarioId}`;
    
    this.http.get<UsuarioResponseBackend>(apiUrl).subscribe({
      next: (usuarioResponse) => {
        console.log('UsuarioResponse completo:', usuarioResponse);
        
        if (usuarioResponse.tickets && Array.isArray(usuarioResponse.tickets)) {
          const ticketsDetallados: TicketDetallado[] = usuarioResponse.tickets.map((ticketBackend) => {
            console.log('Ticket del backend - tipo:', ticketBackend.tipo, 'evento:', ticketBackend.evento);
            
            const ticket: TicketDetallado = {
              codigoQR: ticketBackend.codigoQR || 'Sin código QR',
              tipo: ticketBackend.tipo || 'General',
              fechaVisita: ticketBackend.fecha || new Date().toISOString(),
            };

            if (ticketBackend.evento) {
              ticket.evento = {
                id: ticketBackend.evento.id,
                nombre: ticketBackend.evento.nombre,
                fechaHora: ticketBackend.evento.fechaHora,
                aforo: ticketBackend.evento.aforo,
                costoAdicional: ticketBackend.evento.costoAdicional
              };
            }

            return ticket;
          });

          this.tickets.set(ticketsDetallados);
          console.log('Tickets procesados:', ticketsDetallados);
        } else {
          this.tickets.set([]);
        }

        const atraccionesVisitadas: Atraccion[] = [];
        if (usuarioResponse.roles && Array.isArray(usuarioResponse.roles)) {
          usuarioResponse.roles.forEach((rol: RolData) => {
            if (rol.visita && Array.isArray(rol.visita)) {
              rol.visita.forEach((visita: VisitaData) => {
                if (visita && typeof visita === 'object') {
                  atraccionesVisitadas.push({
                    nombre: visita.atraccionNombre || visita.nombre || 'Atracción sin nombre',
                    descripcion: visita.descripcion || undefined,
                    fechaVisita: visita.fechaHora || visita.fecha || new Date().toISOString()
                  });
                }
              });
            }
          });
        }
        this.atracciones.set(atraccionesVisitadas);
        console.log('Atracciones procesadas:', atraccionesVisitadas);

        const eventosAsistidos: Evento[] = [];
        if (usuarioResponse.tickets && Array.isArray(usuarioResponse.tickets)) {
          usuarioResponse.tickets.forEach(ticket => {
            const tipoNormalizado = ticket.tipo?.toLowerCase().trim() || '';
            const esEvento = tipoNormalizado === 'evento' || tipoNormalizado.includes('evento');
            
            if (esEvento && ticket.evento) {
              eventosAsistidos.push({
                nombre: ticket.evento.nombre,
                descripcion: `Aforo: ${ticket.evento.aforo} personas - Costo adicional: $${ticket.evento.costoAdicional}`,
                fechaHora: ticket.evento.fechaHora
              });
            }
          });
        }
        this.eventos.set(eventosAsistidos);
        console.log('Eventos procesados:', eventosAsistidos);

        this.isLoading.set(false);
      },
      error: (err) => {
        console.error('Error al cargar datos de actividad:', err);
        this.error.set('Error al cargar la información de actividad');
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