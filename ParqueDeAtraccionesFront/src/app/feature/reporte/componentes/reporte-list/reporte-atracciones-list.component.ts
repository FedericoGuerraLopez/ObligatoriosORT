import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReporteUsoAtraccion } from '../../modelos/reporte-uso-atracciones.models';
import { ReporteAtraccionCardComponent } from '../reporte-card/reporte-atraccion-card.component';

@Component({
  selector: 'app-reporte-atracciones-list',
  standalone: true,
  imports: [CommonModule, ReporteAtraccionCardComponent],
  templateUrl: './reporte-atracciones-list.component.html',
  styleUrls: ['./reporte-atracciones-list.component.css'],
})
export class ReporteAtraccionesListComponent {
  @Input({ required: true }) items: ReporteUsoAtraccion[] = [];
  @Input() isLoading = false;
  @Input() error: string | null = null;
}
