import { Component, OnInit, effect, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, Router } from '@angular/router';
import { AtraccionCardComponent } from '../atracciones-card/atracciones-card.component';
import { Atraccion } from '../../../../../shared/atraccion/models/atraccion.models';
import { AtraccionService } from '../../services/atraccion.service';
import { IncidenciaListComponent } from '../../../../incidencias/components/incidencia-list/incidencia-list.component';
import { RoleService } from '../../../../../shared/Rol/Rol.service';

@Component({
  selector: 'app-atracciones-list',
  standalone: true,
  imports: [
    CommonModule,
    AtraccionCardComponent,
    RouterLink,
    IncidenciaListComponent,
  ],
  templateUrl: './atracciones-list.component.html',
  styleUrls: ['./atracciones-list.component.css'],
})
export class AtraccionesListComponent implements OnInit {
  private roleService = inject(RoleService);

  atraccionSeleccionada = signal<Atraccion | null>(null);
  esAdministrador = signal<boolean>(false);

  constructor(
    public atraccionService: AtraccionService,
    private router: Router,
  ) {
    effect(() => {
      const atracciones = this.atraccionService.atracciones();
    });
  }

  ngOnInit(): void {
    this.verificarRolAdministrador();
    this.atraccionService.cargarAtracciones();
  }

  private verificarRolAdministrador(): void {
    this.esAdministrador.set(this.roleService.esAdministrador());
  }

  eliminarAtraccion(atraccion: Atraccion): void {
    if (!atraccion.id) {
      alert('ERROR: No se pudo obtener el ID de la atracción');
      return;
    }

    if (
      confirm(`¿Estás seguro de que deseas eliminar "${atraccion.nombre}"?`)
    ) {
      this.atraccionService.eliminarAtraccion(atraccion.id).subscribe({
        next: () => {
          alert('Atracción eliminada exitosamente');
          this.atraccionService.cargarAtracciones();
        },
        error: (error) => {
          alert(`Error al eliminar: ${error.message || 'Error desconocido'}`);
        },
      });
    }
  }

  verIncidencias(atraccion: Atraccion): void {
    this.atraccionSeleccionada.set(atraccion);
  }

  cerrarIncidencias(): void {
    this.atraccionSeleccionada.set(null);
  }

  modificarAtraccion(atraccion: Atraccion): void {
    if (!atraccion.id) {
      alert('ERROR: No se pudo obtener el ID de la atracción');
      return;
    }
    this.router.navigate(['/agregar-atraccion'], {
      queryParams: { id: atraccion.id },
    });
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
