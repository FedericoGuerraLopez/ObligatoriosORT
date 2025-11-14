import { Component, Input, Output, EventEmitter, OnInit, signal, inject } from '@angular/core';
import { Atraccion } from '../../../../../shared/atraccion/models/atraccion.models';
import { AtraccionService } from '../../services/atraccion.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-atraccion-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './atracciones-card.component.html',
  styleUrls: ['./atracciones-card.component.css']
})
export class AtraccionCardComponent implements OnInit {
  @Input() atraccion!: Atraccion;
  @Output() delete = new EventEmitter<Atraccion>();
  @Output() edit = new EventEmitter<Atraccion>();
  @Output() modify = new EventEmitter<Atraccion>();

  private atraccionService = inject(AtraccionService);

  aforoActual = signal<number | null>(null);
  capacidadRestante = signal<number | null>(null);
  cargandoAforo = signal<boolean>(false);

  ngOnInit(): void {
    this.cargarDatosAforo();
  }

  private cargarDatosAforo(): void {
    if (!this.atraccion.id) return;

    this.cargandoAforo.set(true);

    this.atraccionService.obtenerAforoActual(this.atraccion.id).subscribe({
      next: (aforo) => {
        this.aforoActual.set(aforo);
      },
      error: (error) => {
        console.error('Error al obtener aforo actual:', error);
        this.aforoActual.set(0);
      }
    });

    this.atraccionService.obtenerCapacidadRestante(this.atraccion.id).subscribe({
      next: (capacidad) => {
        this.capacidadRestante.set(capacidad);
        this.cargandoAforo.set(false);
      },
      error: (error) => {
        console.error('Error al obtener capacidad restante:', error);
        this.capacidadRestante.set(0);
        this.cargandoAforo.set(false);
      }
    });
  }

  onDelete(): void {
    this.delete.emit(this.atraccion);
  }

  onEdit(): void {
    this.edit.emit(this.atraccion);
  }

  onModify(): void {
    this.modify.emit(this.atraccion);
  }
}