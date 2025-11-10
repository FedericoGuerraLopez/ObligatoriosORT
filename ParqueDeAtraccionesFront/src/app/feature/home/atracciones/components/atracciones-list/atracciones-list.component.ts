import { Component, OnInit, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AtraccionCardComponent } from '../atracciones-card/atracciones-card.component';
import { Atraccion } from '../../models/atraccion.models';
import { AtraccionService } from '../../services/atraccion.service';

@Component({
  selector: 'app-atracciones-list',
  standalone: true,
  imports: [CommonModule, AtraccionCardComponent],
  templateUrl: './atracciones-list.component.html',
  styleUrls: ['./atracciones-list.component.css']
})
export class AtraccionesListComponent implements OnInit {
  
  constructor(public atraccionService: AtraccionService) {
    // Effect para reaccionar a cambios en las atracciones
    effect(() => {
      const atracciones = this.atraccionService.atracciones();
      console.log('Atracciones cargadas:', atracciones);
    });
  }

  ngOnInit(): void {
    // Cargar atracciones al inicializar el componente
    this.atraccionService.cargarAtracciones();
  }

  /** Getter para obtener las atracciones desde el servicio */
  get items(): Atraccion[] {
    return this.atraccionService.atracciones();
  }

  /** Getter para verificar si está cargando */
  get isLoading(): boolean {
    return this.atraccionService.isLoading();
  }

  /** Getter para obtener mensaje de error */
  get error(): string | null {
    return this.atraccionService.error();
  }
}