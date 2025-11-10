import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../shared/enviroment';
import { Atraccion } from '../models/atraccion.models';

@Injectable({
  providedIn: 'root'
})
export class AtraccionService {
  private apiUrl = `${environment.apiUrl}/atracciones`;
  
  // Signal para almacenar las atracciones
  atracciones = signal<Atraccion[]>([]);
  isLoading = signal<boolean>(false);
  error = signal<string | null>(null);

  constructor(private http: HttpClient) {}

  /**
   * Obtiene todas las atracciones desde el backend
   */
  obtenerAtracciones(): Observable<Atraccion[]> {
    return this.http.get<Atraccion[]>(this.apiUrl);
  }

  /**
   * Carga las atracciones y actualiza el signal
   */
  cargarAtracciones(): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.obtenerAtracciones().subscribe({
      next: (atracciones) => {
        this.atracciones.set(atracciones);
        this.isLoading.set(false);
      },
      error: (err) => {
        console.error('Error al cargar atracciones:', err);
        this.error.set('Error al cargar las atracciones');
        this.isLoading.set(false);
      }
    });
  }

  /**
   * Obtiene una atracción por ID
   */
  obtenerAtraccionPorId(id: string): Observable<Atraccion> {
    return this.http.get<Atraccion>(`${this.apiUrl}/${id}`);
  }
}