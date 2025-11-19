import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  PuntuacionHistorial,
  SaldoResponse,
} from '../modelos/puntuacion-historial.models';
import { environment } from '../../../../enviroments/environment';


@Injectable({ providedIn: 'root' })
export class PuntuacionHistorialService {
  private readonly API_URL = `${environment.apiUrl}`;
  private http = inject(HttpClient);

  private obtenerUsuarioIdActual(): string {
    const id = localStorage.getItem('usuarioId');
    if (!id) {
      throw new Error(
        'No se encontró el usuarioId en el almacenamiento local.',
      );
    }
    return id;
  }

  obtenerHistorial(
    desde?: string,
    hasta?: string,
  ): Observable<PuntuacionHistorial[]> {
    const usuarioId = this.obtenerUsuarioIdActual();

    let params = new HttpParams();
    if (desde) {
      params = params.set('desde', desde);
    }
    if (hasta) {
      params = params.set('hasta', hasta);
    }

    return this.http.get<PuntuacionHistorial[]>(
      `${this.API_URL}/usuarios/${usuarioId}/puntos/historial`,
      { params },
    );
  }

  obtenerSaldo(): Observable<SaldoResponse> {
    const usuarioId = this.obtenerUsuarioIdActual();
    return this.http.get<SaldoResponse>(
      `${this.API_URL}/usuarios/${usuarioId}/puntos/saldo`,
    );
  }
}
