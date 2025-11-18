import { Component, OnInit, effect, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { EventosCardComponent } from '../eventos-card/eventos-card.component';
import { EventosService } from '../../services/eventosTematicos.service';
import { EventoTematicoResponse } from '../../../../../shared/eventoTematico/models/eventoTematico.models';
import { RoleService } from '../../../../../shared/Rol/Rol.service';

@Component({
  selector: 'app-eventos-list',
  standalone: true,
  imports: [CommonModule, EventosCardComponent, RouterLink],
  templateUrl: './eventos-list.component.html',
  styleUrls: ['./eventos-list.component.css']
})
export class EventosListComponent implements OnInit {

  private roleService = inject(RoleService);
  esAdministrador = signal<boolean>(false);
  
  constructor(public eventoService: EventosService) {
    effect(() => {
      const eventos = this.eventoService.eventos();
      console.log('Eventos cargados:', eventos);
    });
  }

  ngOnInit(): void {
    this.verificarRolAdministrador();
    this.eventoService.cargarEventos();
  }

  private verificarRolAdministrador(): void {
    this.esAdministrador.set(this.roleService.esAdministrador());
  }

  eliminarEvento(evento: EventoTematicoResponse): void {
    if (!evento.id) {
      alert('ERROR: No se pudo obtener el ID del evento');
      return;
    }
    
    if (confirm(`¿Estás seguro de que deseas eliminar "${evento.nombre}"?`)) {
      this.eventoService.eliminarEvento(evento.id).subscribe({
        next: () => {
          alert('Evento eliminado exitosamente');
          this.eventoService.cargarEventos();
        },
        error: (error) => {
          alert(`Error al eliminar: ${error.message || 'Error desconocido'}`);
        }
      });
    }
  }

  get items(): EventoTematicoResponse[] {
    return this.eventoService.eventos();
  }

  get isLoading(): boolean {
    return this.eventoService.isLoading();
  }

  get error(): string | null {
    return this.eventoService.error();
  }
}