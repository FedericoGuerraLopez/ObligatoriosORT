import {
  Component,
  Input,
  Output,
  EventEmitter,
  inject,
  signal,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { EventoTematicoResponse } from '../../../../../shared/eventoTematico/modelos/eventoTematico.models';
import { RoleService } from '../../../../../shared/Rol/servicios/Rol.service';

@Component({
  selector: 'app-eventos-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './eventos-card.component.html',
  styleUrls: ['./eventos-card.component.css'],
})
export class EventosCardComponent {
  @Input({ required: true }) evento!: EventoTematicoResponse;
  @Output() delete = new EventEmitter<EventoTematicoResponse>();

  private roleService = inject(RoleService);

  esAdministrador = signal<boolean>(false);
  expanded = false;

  ngOnInit(): void {
    this.verificarRolAdministrador();
  }

  toggle(): void {
    this.expanded = !this.expanded;
  }

  private verificarRolAdministrador(): void {
    this.esAdministrador.set(this.roleService.esAdministrador());
  }

  get atraccionesVisibles(): string[] {
    if (this.expanded) return this.evento.atracciones.map((a) => a.nombre);
    return this.evento.atracciones.slice(0, 6).map((a) => a.nombre);
  }

  get hayMas(): boolean {
    return this.evento?.atracciones?.length > 6;
  }

  get fechaFormateada(): Date {
    return new Date(this.evento.fechaHora);
  }

  get horaFormateada(): string {
    const fecha = new Date(this.evento.fechaHora);
    return fecha.toLocaleTimeString('es-UY', {
      hour: '2-digit',
      minute: '2-digit',
    });
  }

  onDelete(): void {
    this.delete.emit(this.evento);
  }
}
