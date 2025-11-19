import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  FechaHoraResponse,
  FechaHoraRequest,
} from '../models/fecha-hora.models';
import { environment } from '../../../shared/enviroment';

@Injectable({ providedIn: 'root' })
export class FechaHoraService {
  private apiUrl = `${environment.apiUrl}/FechaHoras`;
  private http = inject(HttpClient);

  obtener(): Observable<FechaHoraResponse> {
    return this.http.get<FechaHoraResponse>(this.apiUrl);
  }

  configurar(req: FechaHoraRequest): Observable<void> {
    return this.http.post<void>(this.apiUrl, req);
  }
}
