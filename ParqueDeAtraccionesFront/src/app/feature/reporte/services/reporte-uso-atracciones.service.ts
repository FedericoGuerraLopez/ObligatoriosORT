import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ReporteUsoAtraccion } from '../models/reporte-uso-atracciones.models';

const BASE_URL = 'http://localhost:5082';

@Injectable({ providedIn: 'root' })
export class ReporteUsoAtraccionesService {
  private http = inject(HttpClient);

  obtenerUsoAtracciones(
    desde: string,
    hasta: string,
  ): Observable<ReporteUsoAtraccion[]> {
    let params = new HttpParams().set('desde', desde).set('hasta', hasta);

    return this.http.get<ReporteUsoAtraccion[]>(
      `${BASE_URL}/Reportes/uso-atracciones`,
      { params },
    );
  }
}
