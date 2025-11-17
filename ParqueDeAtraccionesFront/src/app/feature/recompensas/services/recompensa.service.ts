import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { Recompensa, CrearRecompensaRequest, CanjeRequest } from '../models/recompensa.models';

const BASE_URL = 'http://localhost:5082';

@Injectable({ providedIn: 'root' })
export class RecompensasService {
  constructor(private http: HttpClient) {}

  obtenerTodas(): Observable<Recompensa[]> {
    return this.http.get<Recompensa[]>(`${BASE_URL}/recompensas`);
  }

  crear(req: CrearRecompensaRequest): Observable<string> {
    return this.http
      .post(`${BASE_URL}/recompensas`, req, { responseType: 'text' })
      .pipe(map(id => id.replace(/"/g, '')));
  }

  canjear(recompensaId: string, req: CanjeRequest): Observable<string> {
    return this.http
      .post(`${BASE_URL}/recompensas/${recompensaId}/canjes`, req, { responseType: 'text' })
      .pipe(map(id => id.replace(/"/g, '')));
  }

  eliminar(recompensaId: string): Observable<void> {
    return this.http.delete<void>(`${BASE_URL}/recompensas/${recompensaId}`);
  }
}