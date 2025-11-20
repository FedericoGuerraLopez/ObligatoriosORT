import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../../enviroments/environment';
import {
  AtraccionResponse,
  AtraccionRequest,
} from '../../../../../shared/atraccion/modelos/atraccion.models';
import { Incidencia } from '../../../../../shared/incidencia/modelos/incidencia.models';

@Injectable({
  providedIn: 'root',
})
export class AtraccionService {
  private apiUrl = `${environment.apiUrl}/atracciones`;
  atracciones = signal<AtraccionResponse[]>([]);
  isLoading = signal<boolean>(false);
  error = signal<string | null>(null);

  constructor(private http: HttpClient) {}

  obtenerAtracciones(): Observable<AtraccionResponse[]> {
    return this.http.get<AtraccionResponse[]>(this.apiUrl);
  }

  cargarAtracciones(): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.obtenerAtracciones().subscribe({
      next: (atracciones) => {
        this.atracciones.set(atracciones);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.error.set('Error al cargar las atracciones');
        this.isLoading.set(false);
      },
    });
  }

  obtenerAtraccionPorId(id: string): Observable<AtraccionResponse> {
    return this.http.get<AtraccionResponse>(`${this.apiUrl}/${id}`);
  }

  eliminarAtraccion(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  obtenerIncidenciasPorAtraccion(
    idAtraccion: string,
  ): Observable<Incidencia[]> {
    return this.http.get<Incidencia[]>(
      `${this.apiUrl}/${idAtraccion}/incidencias`,
    );
  }

  actualizarAtraccion(
    id: string,
    atraccionData: AtraccionRequest,
  ): Observable<AtraccionResponse> {
    return this.http.put<AtraccionResponse>(
      `${this.apiUrl}/${id}`,
      atraccionData,
    );
  }

  obtenerAforoActual(id: string): Observable<number> {
    return this.http.get<number>(`${this.apiUrl}/${id}/aforo-actual`);
  }

  obtenerCapacidadRestante(id: string): Observable<number> {
    return this.http.get<number>(
      `${this.apiUrl}/${id}/capacidadRestante-actual`,
    );
  }
}
