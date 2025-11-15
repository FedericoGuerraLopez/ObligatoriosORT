import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { FechaHoraResponse, FechaHoraRequest } from '../models/fecha-hora.models';

const BASE_URL = 'http://localhost:5082/FechaHoras';

@Injectable({ providedIn: 'root' })
export class FechaHoraService {

  private http = inject(HttpClient);

  obtener(): Observable<FechaHoraResponse> {
    return this.http.get<FechaHoraResponse>(BASE_URL);
  }

  configurar(req: FechaHoraRequest): Observable<void> {
    return this.http.post<void>(BASE_URL, req);
  }
}
