import { Component, Input } from '@angular/core';
import { Atraccion } from '../../../../../shared/atraccion/models/atraccion.models';

@Component({
  selector: 'app-atraccion-card',
  standalone: true,
  templateUrl: './atracciones-card.component.html',
  styleUrls: ['./atracciones-card.component.css']
})
export class AtraccionCardComponent {
  @Input() atraccion!: Atraccion;
}