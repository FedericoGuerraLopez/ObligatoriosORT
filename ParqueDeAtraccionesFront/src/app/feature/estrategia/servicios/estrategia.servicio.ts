import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../enviroments/environment';
import { EstrategiaResponse, EstrategiaRequest, PluginInfo } from '../modelos/estrategia.modelo';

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

  obtenerPlugins(): Observable<PluginInfo[]> {
    return this.http.get<PluginInfo[]>(`${this.apiUrl}/plugins`);
  }
}