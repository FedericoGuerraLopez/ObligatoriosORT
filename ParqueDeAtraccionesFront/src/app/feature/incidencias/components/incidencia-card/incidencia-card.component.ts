import { Component, Input, Output, EventEmitter, signal, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Incidencia } from '../../models/incidencia.models';
import { IncidenciaService } from '../../services/incidencia.service';
import { FechaHoraService } from '../../../fecha-hora/services/fecha-hora.service';

@Component({
  selector: 'app-incidencia-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './incidencia-card.component.html',
  styleUrls: ['./incidencia-card.component.css']
})
export class IncidenciaCardComponent implements OnInit, OnDestroy {
  @Input({ required: true }) incidencia!: Incidencia;
  @Output() incidenciaEliminada = new EventEmitter<void>();

  eliminando = signal(false);
  fechaSistema = signal<Date | null>(null);

  private incidenciaService = inject(IncidenciaService);
  private fechaHoraService = inject(FechaHoraService);
  private intervalo?: ReturnType<typeof setInterval>;

  ngOnInit(): void {
    this.cargarFechaSistema();
    // Actualizar la fecha cada 1 segundo
    this.intervalo = setInterval(() => {
      this.cargarFechaSistema();
    }, 1000);
  }

  ngOnDestroy(): void {
    if (this.intervalo) {
      clearInterval(this.intervalo);
    }
  }

  private cargarFechaSistema(): void {
    this.fechaHoraService.obtener().subscribe({
      next: (response) => {
        this.fechaSistema.set(new Date(response.fechaHora));
      },
      error: () => {
        this.fechaSistema.set(new Date());
      }
    });
  }

  get estaActiva(): boolean {
    const ahora = this.fechaSistema();
    if (!ahora) return false;

    const inicio = new Date(this.incidencia.fechaHoraInicio);
    const fin = new Date(this.incidencia.fechaHoraFin);
    return ahora >= inicio && ahora < fin;
  }

  get estaPendiente(): boolean {
    const ahora = this.fechaSistema();
    if (!ahora) return false;

    const inicio = new Date(this.incidencia.fechaHoraInicio);
    return ahora < inicio;
  }

  get estadoTexto(): string {
    if (this.estaActiva) {
      return 'Activa';
    } else if (this.estaPendiente) {
      return 'Pendiente';
    } else {
      return 'Finalizada';
    }
  }

  get estadoClase(): string {
    if (this.estaActiva) {
      return 'bg-danger';  // Rojo para activa
    } else if (this.estaPendiente) {
      return 'bg-warning';  // Amarillo para pendiente
    } else {
      return 'bg-secondary';  // Gris para finalizada
    }
  }

  eliminarIncidencia(): void {
    this.eliminando.set(true);

    this.incidenciaService.eliminarIncidencia(this.incidencia.id).subscribe({
      next: () => {
        this.eliminando.set(false);
        this.incidenciaEliminada.emit();
      },
      error: (error) => {
        this.eliminando.set(false);
        console.error('Error al eliminar incidencia:', error);
        alert('Error al eliminar la incidencia: ' + error.message);
      }
    });
  }
}
