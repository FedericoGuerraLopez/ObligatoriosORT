import { Component, OnInit, inject, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReporteUsoAtraccionesService } from './servicios/reporte-uso-atracciones.service';
import { ReporteUsoAtraccion } from './modelos/reporte-uso-atracciones.models';
import { NavbarComponent } from '../home/componentes/navegador/Navbar.component';
import {
  SeleccionarRangoFechasComponent,
  RangoFechas,
} from './componentes/reporte-fechas/seleccionar-rango-fechas.component';
import { ReporteAtraccionesListComponent } from './componentes/reporte-list/reporte-atracciones-list.component';

@Component({
  selector: 'app-reporte-uso-atracciones',
  standalone: true,
  imports: [
    CommonModule,
    NavbarComponent,
    SeleccionarRangoFechasComponent,
    ReporteAtraccionesListComponent,
  ],
  templateUrl: './reporte-uso-atracciones.component.html',
  styleUrls: ['./reporte-uso-atracciones.component.css'],
})
export class ReporteUsoAtraccionesComponent implements OnInit {
  private svc = inject(ReporteUsoAtraccionesService);

  @ViewChild(SeleccionarRangoFechasComponent)
  rangoFechasComponent!: SeleccionarRangoFechasComponent;

  items: ReporteUsoAtraccion[] = [];
  isLoading = false;
  error: string | null = null;

  ngOnInit(): void {}

  onRangoSeleccionado(rango: RangoFechas): void {
    this.error = null;
    this.isLoading = true;
    this.items = [];

    if (this.rangoFechasComponent) {
      this.rangoFechasComponent.setLoading(true);
    }

    this.svc.obtenerUsoAtracciones(rango.desde, rango.hasta).subscribe({
      next: (data) => {
        this.items = data;
        this.isLoading = false;
        if (this.rangoFechasComponent) {
          this.rangoFechasComponent.setLoading(false);
        }
      },
      error: () => {
        this.error = 'No se pudo obtener el reporte de uso de atracciones.';
        this.isLoading = false;
        if (this.rangoFechasComponent) {
          this.rangoFechasComponent.setLoading(false);
        }
      },
    });
  }
}
