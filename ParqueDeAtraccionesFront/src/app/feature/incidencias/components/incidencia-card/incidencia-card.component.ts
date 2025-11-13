import { Component, Input, Output, EventEmitter, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Incidencia } from '../../models/incidencia.models';
import { IncidenciaService } from '../../services/incidencia.service';

@Component({
  selector: 'app-incidencia-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './incidencia-card.component.html',
  styleUrls: ['./incidencia-card.component.css']
})
export class IncidenciaCardComponent {
  @Input({ required: true }) incidencia!: Incidencia;
  @Output() incidenciaEliminada = new EventEmitter<void>();

  eliminando = signal(false);
  mostrarConfirmacion = signal(false);

  constructor(private incidenciaService: IncidenciaService) {}

  get estaActiva(): boolean {
    const ahora = new Date();
    const inicio = new Date(this.incidencia.fechaHoraInicio);
    const fin = new Date(this.incidencia.fechaHoraFin);
    return ahora >= inicio && ahora < fin;
  }

  get estaPendiente(): boolean {
    const ahora = new Date();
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

  solicitarConfirmacion(): void {
    this.mostrarConfirmacion.set(true);
  }

  cancelarEliminacion(): void {
    this.mostrarConfirmacion.set(false);
  }

  confirmarEliminacion(): void {
    this.eliminando.set(true);

    this.incidenciaService.eliminarIncidencia(this.incidencia.id).subscribe({
      next: () => {
        this.eliminando.set(false);
        this.mostrarConfirmacion.set(false);
        this.incidenciaEliminada.emit();
      },
      error: (error) => {
        this.eliminando.set(false);
        this.mostrarConfirmacion.set(false);
        console.error('Error al eliminar incidencia:', error);
        alert('Error al eliminar la incidencia: ' + error.message);
      }
    });
  }
}
