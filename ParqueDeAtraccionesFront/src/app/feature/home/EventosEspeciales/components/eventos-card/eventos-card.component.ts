import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EventoEspecial } from '../../models/eventos-especiales.models';

@Component({
  selector: 'app-eventos-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './eventos-card.component.html',
  styleUrls: ['./eventos-card.component.css']
})


export class EventosCardComponent {
  @Input({ required: true }) evento!: EventoEspecial;

  expanded = false;

  toggle(): void { this.expanded = !this.expanded; }

  get atraccionesVisibles(): string[] {
    if (this.expanded) return this.evento.atraccionesIncluidas;
    return this.evento.atraccionesIncluidas.slice(0, 6);
  }

  get hayMas(): boolean {
    return this.evento?.atraccionesIncluidas?.length > 6;
  }
}
