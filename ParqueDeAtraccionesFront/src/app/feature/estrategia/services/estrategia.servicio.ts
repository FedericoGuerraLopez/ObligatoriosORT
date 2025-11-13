import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../shared/enviroment';
import { EstrategiaResponse, EstrategiaRequest } from '../models/estrategia';

@Injectable({
  providedIn: 'root'
})
export class EstrategiaService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/estrategiapuntuacion`;

  obtenerEstrategiaActiva(): Observable<EstrategiaResponse> {
    return this.http.get<EstrategiaResponse>(`${this.apiUrl}/activa`);
  }

  cambiarEstrategiaActiva(request: EstrategiaRequest): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/activa`, request);
  }
}