import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AtraccionCardComponent } from '../atracciones-card/atracciones-card.component';
import { Atraccion } from '../../models/atraccion.models'



@Component({
  selector: 'app-atracciones-list',
  standalone: true,
  imports: [CommonModule, AtraccionCardComponent],
  templateUrl: './atracciones-list.component.html',
  styleUrls: ['./atracciones-list.component.css']
})
export class AtraccionesListComponent {
  @Input() atracciones: Atraccion[] | null = null;

  /** Datos mock para demo*/
  demo: Atraccion[] = [
    {
      nombre: 'La Tormenta del Dragón',
      descripcion: 'Una montaña rusa con giros imposibles y caídas vertiginosas.',
      tipo: 'Montaña rusa',
      edadMinima: 12,
      capacidadMaxima: 24
    },
    {
      nombre: 'Vuelo Andino 4D',
      descripcion: 'Simulador inmersivo con efectos de viento y lluvia.',
      tipo: 'Simulador',
      edadMinima: 8,
      capacidadMaxima: 16
    },
    {
      nombre: 'Show Nocturno Aurora',
      descripcion: 'Espectáculo de luces, agua y música en vivo.',
      tipo: 'Espectáculo',
      edadMinima: 0,
      capacidadMaxima: 200
    },
    {
      nombre: 'Zona RoboLab',
      descripcion: 'Área interactiva con minijuegos de lógica y robots.',
      tipo: 'Zona interactiva',
      edadMinima: 6,
      capacidadMaxima: 30
    }
  ];

  /** Getter: usa input si existe, si no usa mock */
  get items(): Atraccion[] {
    return this.atracciones ?? this.demo;
  }
}
