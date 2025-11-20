import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../enviroments/environment';
import { AtraccionRequest } from '../../../shared/atraccion/modelos/atraccion.models';

@Injectable({
  providedIn: 'root',
})
export class AgregarAtraccionService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/atracciones`;

  agregarAtraccion(atraccion: AtraccionRequest): Observable<string> {
    return this.http.post<string>(this.apiUrl, atraccion);
  }
}
