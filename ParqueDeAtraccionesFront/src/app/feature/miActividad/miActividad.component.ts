import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavbarComponent } from '../home/componentes/navegador/Navbar.component';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../enviroments/environment';
import { UsuarioResponse } from '../../shared/usuario/models/usuario.models';
import {
  TicketDetallado,
  Atraccion,
  Evento,
  VisitaBackend,
} from './modelos/miActividad.model';
type SeccionActividad = 'tickets' | 'atracciones' | 'eventos';

@Component({
  selector: 'app-mi-actividad',
  standalone: true,
  imports: [CommonModule, NavbarComponent],
  templateUrl: './miActividad.component.html',
  styleUrls: ['./miActividad.component.css'],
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

    const apiUrlUsuario = `${environment.apiUrl}/usuarios/${usuarioId}`;

    this.http.get<UsuarioResponse>(apiUrlUsuario).subscribe({
      next: (usuarioResponse) => {
        if (usuarioResponse.tickets && Array.isArray(usuarioResponse.tickets)) {
          const ticketsProcesados: TicketDetallado[] =
            usuarioResponse.tickets.map((ticket) => ({
              codigoQR: 'Sin código QR',
              tipo: ticket.tipo || 'General',
              fechaVisita: ticket.fecha,
              evento: ticket.evento
                ? {
                    id: ticket.evento.id,
                    nombre: ticket.evento.nombre,
                    fechaHora: ticket.evento.fechaHora,
                    aforo: ticket.evento.aforo,
                    costoAdicional: ticket.evento.costoAdicional,
                  }
                : undefined,
            }));
          this.tickets.set(ticketsProcesados);
        } else {
          this.tickets.set([]);
        }

        this.eventos.set([]);
        this.cargarVisitas(usuarioId);
      },
      error: (err) => {
        this.error.set('Error al cargar la información del usuario');
        this.isLoading.set(false);
      },
    });
  }

  private cargarVisitas(usuarioId: string): void {
    const apiUrlVisitas = `${environment.apiUrl}/usuarios/${usuarioId}/visitas`;

    this.http.get<VisitaBackend[]>(apiUrlVisitas).subscribe({
      next: (visitas) => {
        if (!visitas || visitas.length === 0) {
          this.atracciones.set([]);
          this.isLoading.set(false);
          return;
        }

        const atraccionesPromises = visitas.map((visita) => {
          const apiUrlAtraccion = `${environment.apiUrl}/atracciones/${visita.atraccionId}`;
          return this.http
            .get<{ nombre: string; descripcion: string }>(apiUrlAtraccion)
            .toPromise();
        });

        Promise.all(atraccionesPromises)
          .then((atracciones) => {
            const atraccionesVisitadas: Atraccion[] = visitas.map(
              (visita, index) => ({
                nombre: atracciones[index]?.nombre || 'Atracción desconocida',
                descripcion: atracciones[index]?.descripcion,
                fechaVisita: visita.fechaVisita,
              }),
            );

            this.atracciones.set(atraccionesVisitadas);
            this.isLoading.set(false);
          })
          .catch((err) => {
            const atraccionesVisitadas: Atraccion[] = visitas.map((visita) => ({
              nombre: 'Atracción desconocida',
              fechaVisita: visita.fechaVisita,
            }));
            this.atracciones.set(atraccionesVisitadas);
            this.isLoading.set(false);
          });
      },
      error: (err) => {
        this.atracciones.set([]);
        this.isLoading.set(false);
      },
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
        year: 'numeric',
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
        minute: '2-digit',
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
