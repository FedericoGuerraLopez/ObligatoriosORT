import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { CrearVisitaRequest, Atraccion, Usuario } from '../models/visita.models';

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
    return this.http
      .post(`${BASE_URL}/visitas`, req, { responseType: 'text' })
      .pipe(map(text => text.replace(/"/g, '')));
  }
}
