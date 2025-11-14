import { Component, OnInit, OnChanges, SimpleChanges, Input, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IncidenciaCardComponent } from '../incidencia-card/incidencia-card.component';
import { IncidenciaFormComponent } from '../incidencia-form/incidencia-form.component';
import { Incidencia } from '../../models/incidencia.models';
import { IncidenciaService } from '../../services/incidencia.service';
import { AtraccionService } from '../../../home/atracciones/services/atraccion.service';

@Component({
  selector: 'app-incidencia-list',
  standalone: true,
  imports: [CommonModule, IncidenciaCardComponent],
  templateUrl: './incidencia-list.component.html',
  styleUrls: ['./incidencia-list.component.css']
})
export class IncidenciaListComponent implements OnInit, OnChanges {
  @Input() atraccionId?: string;
  incidencias: Incidencia[] = [];
  isLoading = signal<boolean>(false);
  error = signal<string | null>(null);

  constructor(
    public incidenciaService: IncidenciaService,
    private atraccionService: AtraccionService
  ) {}

  ngOnInit(): void {
    this.cargarIncidencias();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['atraccionId'] && !changes['atraccionId'].firstChange) {
      this.cargarIncidencias();
    }
  }

  cargarIncidencias(): void {
    this.isLoading.set(true);
    this.error.set(null);

    console.log('Cargando incidencias para atraccionId:', this.atraccionId);

    if (this.atraccionId) {
      this.atraccionService.obtenerIncidenciasPorAtraccion(this.atraccionId).subscribe({
        next: (incidencias) => {
          console.log('Incidencias recibidas:', incidencias);
          this.incidencias = incidencias.sort((a, b) =>
            new Date(b.fechaHoraInicio).getTime() - new Date(a.fechaHoraInicio).getTime()
          );
          this.isLoading.set(false);
        },
        error: (error) => {
          console.error('Error al cargar incidencias:', error);
          this.error.set('Error al cargar las incidencias de la atracción');
          this.isLoading.set(false);
        }
      });
    } else {
      this.incidenciaService.obtenerIncidencias().subscribe({
        next: (incidencias) => {
          console.log('Todas las incidencias recibidas:', incidencias);
          this.incidencias = incidencias.sort((a, b) =>
            new Date(b.fechaHoraInicio).getTime() - new Date(a.fechaHoraInicio).getTime()
          );
          this.isLoading.set(false);
        },
        error: (error) => {
          console.error('Error al cargar incidencias:', error);
          this.error.set('Error al cargar las incidencias');
          this.isLoading.set(false);
        }
      });
    }
  }

  trackById = (_: number, incidencia: Incidencia) => incidencia.id;
}