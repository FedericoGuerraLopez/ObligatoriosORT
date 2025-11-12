import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IncidenciaCardComponent } from '../incidencia-card/incidencia-card.component';
import { IncidenciaFormComponent } from '../incidencia-form/incidencia-form.component';
import { Incidencia } from '../../models/incidencia.models';
import { IncidenciaService } from '../../services/incidencia.service';

@Component({
  selector: 'app-incidencia-list',
  standalone: true,
  imports: [CommonModule, IncidenciaCardComponent, IncidenciaFormComponent],
  templateUrl: './incidencia-list.component.html',
  styleUrls: ['./incidencia-list.component.css']
})
export class IncidenciaListComponent implements OnInit {
  incidencias: Incidencia[] = [];

  constructor(public incidenciaService: IncidenciaService) {}

  ngOnInit(): void {
    this.cargarIncidencias();
  }

  cargarIncidencias(): void {
    this.incidenciaService.obtenerIncidencias().subscribe({
      next: (incidencias) => {
        this.incidencias = incidencias.sort((a, b) =>
          new Date(b.fechaHoraInicio).getTime() - new Date(a.fechaHoraInicio).getTime()
        );
      },
      error: (error) => {
        console.error('Error al cargar incidencias:', error);
      }
    });
  }

  trackById = (_: number, incidencia: Incidencia) => incidencia.id;
}
