import { Component, Input, Output, EventEmitter  } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EventoTematicoResponse } from '../../../../../shared/eventoTematico/models/eventoTematico.models';

@Component({
  selector: 'app-eventos-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './eventos-card.component.html',
  styleUrls: ['./eventos-card.component.css']
})

export class EventosCardComponent {
  @Input({ required: true }) evento!: EventoTematicoResponse;
  @Output() delete = new EventEmitter<EventoTematicoResponse>();

  expanded = false;

  toggle(): void { 
    this.expanded = !this.expanded; 
  }

  get atraccionesVisibles(): string[] {
    if (this.expanded) return this.evento.atracciones.map(a => a.nombre);
    return this.evento.atracciones.slice(0, 6).map(a => a.nombre);
  }

  get hayMas(): boolean {
    return this.evento?.atracciones?.length > 6;
  }

  get fechaFormateada(): Date {
    return new Date(this.evento.fechaHora);
  }

  get horaFormateada(): string {
    const fecha = new Date(this.evento.fechaHora);
    return fecha.toLocaleTimeString('es-UY', { hour: '2-digit', minute: '2-digit' });
  }

  onDelete(): void {
    this.delete.emit(this.evento);
  }
}