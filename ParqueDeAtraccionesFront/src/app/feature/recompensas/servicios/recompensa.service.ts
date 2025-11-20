import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import {
  Recompensa,
  CrearRecompensaRequest,
  CanjeRequest,
} from '../modelos/recompensa.models';
import { environment } from '../../../../enviroments/environment';
@Injectable({ providedIn: 'root' })
export class RecompensasService {
  constructor(private http: HttpClient) {}
  private readonly API_URL = `${environment.apiUrl}`;

  obtenerTodas(): Observable<Recompensa[]> {
    return this.http.get<Recompensa[]>(`${this.API_URL}/recompensas`);
  }

  crear(req: CrearRecompensaRequest): Observable<string> {
    return this.http
      .post(`${this.API_URL}/recompensas`, req, { responseType: 'text' })
      .pipe(map((id) => id.replace(/"/g, '')));
  }

  canjear(recompensaId: string, req: CanjeRequest): Observable<string> {
    return this.http
      .post(`${this.API_URL}/recompensas/${recompensaId}/canjes`, req, {
        responseType: 'text',
      })
      .pipe(map((id) => id.replace(/"/g, '')));
  }

  eliminar(recompensaId: string): Observable<void> {
    return this.http.delete<void>(
      `${this.API_URL}/recompensas/${recompensaId}`,
    );
  }
}
