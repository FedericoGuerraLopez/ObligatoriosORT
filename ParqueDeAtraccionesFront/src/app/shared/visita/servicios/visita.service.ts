import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import {
  CrearVisitaRequest,
  Atraccion,
  Usuario,
  Visita,
} from '../modelos/visita.models';
import { environment } from '../../../../enviroments/environment';

@Injectable({ providedIn: 'root' })
export class VisitaService {
  private readonly API_URL = `${environment.apiUrl}`;
  private http = inject(HttpClient);

  obtenerUsuarios(): Observable<Usuario[]> {
    return this.http.get<Usuario[]>(`${this.API_URL}/usuarios`);
  }

  obtenerAtracciones(): Observable<Atraccion[]> {
    return this.http.get<Atraccion[]>(`${this.API_URL}/atracciones`);
  }

  crear(req: CrearVisitaRequest): Observable<string> {
    const payload = {
      UsuarioId: req.usuarioId,
      AtraccionId: req.atraccionId,
    };

    return this.http
      .post(`${this.API_URL}/visitas`, payload, { responseType: 'text' })
      .pipe(map((text) => text.replace(/"/g, '')));
  }

  obtenerVisitasPorUsuario(usuarioId: string): Observable<Visita[]> {
    return this.http.get<Visita[]>(`${this.API_URL}/usuarios/${usuarioId}/visitas`);
  }

  marcarSalida(visitaId: string): Observable<void> {
    return this.http.patch<void>(
      `${this.API_URL}/visitas/${visitaId}/salida`,
      null,
    );
  }
}
