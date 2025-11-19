import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ReporteUsoAtraccion } from '../modelos/reporte-uso-atracciones.models';
import { environment } from '../../../../enviroments/environment';

@Injectable({ providedIn: 'root' })
export class ReporteUsoAtraccionesService {
  private readonly API_URL = `${environment.apiUrl}`;
  private http = inject(HttpClient);

  obtenerUsoAtracciones(
    desde: string,
    hasta: string,
  ): Observable<ReporteUsoAtraccion[]> {
    let params = new HttpParams().set('desde', desde).set('hasta', hasta);

    return this.http.get<ReporteUsoAtraccion[]>(
      `${this.API_URL}/Reportes/uso-atracciones`,
      { params },
    );
  }
}
