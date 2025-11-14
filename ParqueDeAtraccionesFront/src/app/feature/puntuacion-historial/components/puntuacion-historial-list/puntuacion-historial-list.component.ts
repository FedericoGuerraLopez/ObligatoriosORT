// src/app/feature/puntuacion-historial/components/puntuacion-historial-list/puntuacion-historial-list.component.ts
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PuntuacionHistorial } from '../../models/puntuacion-historial.models';
import { PuntuacionHistorialService } from '../../services/puntuacion-historial.service';

@Component({
  selector: 'app-puntuacion-historial-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './puntuacion-historial-list.component.html',
  styleUrls: ['./puntuacion-historial-list.component.css']
})
export class PuntuacionHistorialListComponent implements OnInit {

  private svc = inject(PuntuacionHistorialService);

  items: PuntuacionHistorial[] = [];
  isLoading = false;
  error: string | null = null;
  saldoTotal: number | null = null;

  ngOnInit(): void {
    this.cargarSaldo();
    this.cargarHistorial();
  }

  cargarSaldo(): void {
    this.svc.obtenerSaldo().subscribe({
      next: s => this.saldoTotal = s.total,
      error: () => { /* si falla el saldo, no rompemos la pantalla */ }
    });
  }

  cargarHistorial(): void {
    this.isLoading = true;
    this.error = null;

    this.svc.obtenerHistorial().subscribe({
      next: historial => {
        this.items = historial;
        this.isLoading = false;
      },
      error: () => {
        this.error = 'No se pudo cargar el historial de puntos.';
        this.isLoading = false;
      }
    });
  }

  puntosClase(puntos: number): string {
    if (puntos > 0) return 'puntos-positivos';
    if (puntos < 0) return 'puntos-negativos';
    return 'puntos-neutros';
  }
}
