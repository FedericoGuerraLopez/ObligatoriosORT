import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../shared/enviroment';
import { EventoTematicoRequest } from '../../../shared/eventoTematico/modelos/eventoTematico.models';

@Injectable({
  providedIn: 'root'
})
export class AgregarEventoService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/eventos`;

  agregarEvento(evento: EventoTematicoRequest): Observable<string> {
    return this.http.post<string>(this.apiUrl, evento);
  }
}