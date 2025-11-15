// src/app/feature/reportes/components/reporte-uso-atracciones/reporte-uso-atracciones.component.ts
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, FormControl, Validators } from '@angular/forms';
import { ReporteUsoAtraccionesService } from '../../services/reporte-uso-atracciones.service';
import { ReporteUsoAtraccion } from '../../models/reporte-uso-atracciones.models';
import { NavbarComponent } from '../../../home/navegador/Navbar.component';

type RangoForm = FormGroup<{
  desde: FormControl<string>;
  hasta: FormControl<string>;
}>;

@Component({
  selector: 'app-reporte-uso-atracciones',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NavbarComponent],
  templateUrl: './reporte-uso-atracciones.component.html',
  styleUrls: ['./reporte-uso-atracciones.component.css']
})
export class ReporteUsoAtraccionesComponent implements OnInit {

  private fb = inject(FormBuilder);
  private svc = inject(ReporteUsoAtraccionesService);

  filtroForm: RangoForm = this.fb.nonNullable.group({
    desde: this.fb.nonNullable.control('', Validators.required),
    hasta: this.fb.nonNullable.control('', Validators.required)
  });

  items: ReporteUsoAtraccion[] = [];
  isLoading = false;
  error: string | null = null;
  errorFechas: string | null = null;

  ngOnInit(): void {
    // Arranca vacío: no seteamos fechas ni llamamos a buscar().
    // El usuario debe elegir rango y tocar "Filtrar".
  }

  buscar(): void {
    this.error = null;
    this.errorFechas = null;

    if (this.filtroForm.invalid) {
      this.errorFechas = 'Debés seleccionar ambas fechas.';
      return;
    }

    const { desde, hasta } = this.filtroForm.getRawValue();

    const dDesde = new Date(desde);
    const dHasta = new Date(hasta);

    if (dHasta < dDesde) {
      this.errorFechas = 'La fecha "hasta" no puede ser menor que la fecha "desde".';
      return;
    }

    this.isLoading = true;
    this.items = [];

    this.svc.obtenerUsoAtracciones(desde, hasta).subscribe({
      next: (data) => {
        this.items = data;
        this.isLoading = false;
      },
      error: () => {
        this.error = 'No se pudo obtener el reporte de uso de atracciones.';
        this.isLoading = false;
      }
    });
  }
}
