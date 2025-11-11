import { Component, OnInit, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AtraccionCardComponent } from '../atracciones-card/atracciones-card.component';
import { Atraccion } from '../../../../../shared/atraccion/models/atraccion.models';
import { AtraccionService } from '../../services/atraccion.service';

@Component({
  selector: 'app-atracciones-list',
  standalone: true,
  imports: [CommonModule, AtraccionCardComponent, RouterLink],
  templateUrl: './atracciones-list.component.html',
  styleUrls: ['./atracciones-list.component.css']
})
export class AtraccionesListComponent implements OnInit {
  
  constructor(public atraccionService: AtraccionService) {
    effect(() => {
      const atracciones = this.atraccionService.atracciones();
    });
  }

  ngOnInit(): void {
    this.atraccionService.cargarAtracciones();
  }

  eliminarAtraccion(atraccion: Atraccion): void {
    if (!atraccion.id) {
      alert('ERROR: No se pudo obtener el ID de la atracción');
      return;
    }
    
    if (confirm(`¿Estás seguro de que deseas eliminar "${atraccion.nombre}"?`)) {
      this.atraccionService.eliminarAtraccion(atraccion.id).subscribe({
        next: () => {
          alert('Atracción eliminada exitosamente');
          this.atraccionService.cargarAtracciones();
        },
        error: (error) => {
          alert(`Error al eliminar: ${error.message || 'Error desconocido'}`);
        }
      });
    }
  }

  get items(): Atraccion[] {
    return this.atraccionService.atracciones();
  }

  get isLoading(): boolean {
    return this.atraccionService.isLoading();
  }

  get error(): string | null {
    return this.atraccionService.error();
  }
}