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
    // Effect para reaccionar a cambios en las atracciones
    effect(() => {
      const atracciones = this.atraccionService.atracciones();
      console.log('Atracciones cargadas:', atracciones);
    });
  }

  ngOnInit(): void {
    this.atraccionService.cargarAtracciones();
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