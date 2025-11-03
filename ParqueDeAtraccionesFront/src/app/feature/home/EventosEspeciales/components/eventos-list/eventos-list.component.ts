import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EventosCardComponent } from '../eventos-card/eventos-card.component';
import { EventoEspecial } from '../../models/eventos-especiales.models';

@Component({
  selector: 'app-eventos-list',
  standalone: true,
  imports: [CommonModule, EventosCardComponent],
  templateUrl: './eventos-list.component.html',
  styleUrls: ['./eventos-list.component.css']
})
export class EventosListComponent {
  @Input() eventos: EventoEspecial[] | null = null;


  /** Mock de ejemplo */
  demo: EventoEspecial[] = [
    {
      titulo: 'Noche de Luces y Música',
      fecha: '2025-12-15',
      hora: '20:30',
      aforo: 300,
      costoAdicional: 250,
      atraccionesIncluidas: [
        'La Tormenta del Dragón', 'Vuelo Andino 4D', 'Show Nocturno Aurora',
        'RoboLab', 'Carrera Cósmica', 'Torre del Vértigo', 'Caverna Láser'
      ]
    },
    {
      titulo: 'Mañana Familiar',
      fecha: '2025-11-22',
      hora: '10:00',
      aforo: 500,
      costoAdicional: 0,
      atraccionesIncluidas: [
        'Zona RoboLab', 'Circuito Splash', 'Carrusel Vintage', 'MiniTren',
        'Cine 3D Kids'
      ]
    },
    {
      titulo: 'After Office Riders',
      fecha: '2025-12-02',
      hora: '19:00',
      aforo: 180,
      costoAdicional: 150,
      atraccionesIncluidas: [
        'La Tormenta del Dragón', 'Torre del Vértigo', 'Caverna Láser'
      ]
    }
  ];

  /** Fuente final: si llega input lo usa y si no, el mock */
  get items(): EventoEspecial[] {
    return (this.eventos ?? this.demo).slice().sort((a, b) =>
      new Date(a.fecha as string).getTime() - new Date(b.fecha as string).getTime()
    );
  }

  trackByTitulo = (_: number, e: EventoEspecial) => e.titulo;
}
