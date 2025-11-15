// src/app/feature/visitas/services/visita.service.ts
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { CrearVisitaRequest, Atraccion, Usuario, Visita } from '../models/visita.models';

const BASE_URL = 'http://localhost:5082';

@Injectable({ providedIn: 'root' })
export class VisitaService {

  private http = inject(HttpClient);

  obtenerUsuarios(): Observable<Usuario[]> {
    return this.http.get<Usuario[]>(`${BASE_URL}/usuarios`);
  }

  obtenerAtracciones(): Observable<Atraccion[]> {
    return this.http.get<Atraccion[]>(`${BASE_URL}/atracciones`);
  }

  crear(req: CrearVisitaRequest): Observable<string> {
    const payload = {
      UsuarioId: req.usuarioId,
      AtraccionId: req.atraccionId
    };

    return this.http
      .post(`${BASE_URL}/visitas`, payload, { responseType: 'text' })
      .pipe(map(text => text.replace(/"/g, '')));
  }

   obtenerVisitasPorUsuario(usuarioId: string): Observable<Visita[]> {
    return this.http.get<Visita[]>(`${BASE_URL}/usuarios/${usuarioId}/visitas`);
  }

  marcarSalida(visitaId: string): Observable<void> {
    return this.http.patch<void>(`${BASE_URL}/visitas/${visitaId}/salida`, null);
  }
}
