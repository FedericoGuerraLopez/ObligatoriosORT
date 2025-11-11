import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../shared/enviroment';
import { Atraccion } from '../../../shared/atraccion/models/atraccion.models';

@Injectable({
  providedIn: 'root'
})
export class AgregarAtraccionService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/atracciones`;

  agregarAtraccion(atraccion: Atraccion): Observable<string> {
    return this.http.post<string>(this.apiUrl, atraccion);
  }
}