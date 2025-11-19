import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReporteUsoAtraccion } from '../../modelos/reporte-uso-atracciones.models';

@Component({
  selector: 'app-reporte-atraccion-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './reporte-atraccion-card.component.html',
  styleUrls: ['./reporte-atraccion-card.component.css'],
})
export class ReporteAtraccionCardComponent {
  @Input({ required: true }) reporte!: ReporteUsoAtraccion;
}
