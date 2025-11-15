import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../shared/enviroment';
import { EventoTematicoResponse, EventoTematicoRequest } from '../../../../shared/eventoTematico/models/eventoTematico.models';

@Injectable({
  providedIn: 'root'
})
export class EventosService {
  private apiUrl = `${environment.apiUrl}/EventosTematicos`;
  eventos = signal<EventoTematicoResponse[]>([]);
  isLoading = signal<boolean>(false);
  error = signal<string | null>(null);

  constructor(private http: HttpClient) {}

  obtenerEventos(): Observable<EventoTematicoResponse[]> {
    return this.http.get<EventoTematicoResponse[]>(this.apiUrl);
  }

  cargarEventos(): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.obtenerEventos().subscribe({
      next: (atracciones) => {
        this.eventos.set(atracciones);
        this.isLoading.set(false);
      },
      error: (err) => {
        console.error('Error al cargar eventos:', err);
        this.error.set('Error al cargar los eventos');
        this.isLoading.set(false);
      }
    });
  }

  obtenerEventoPorId(id: string): Observable<EventoTematicoResponse> {
    return this.http.get<EventoTematicoResponse>(`${this.apiUrl}/${id}`);
  }

   crearEvento(evento: EventoTematicoRequest): Observable<string> {
    return this.http.post<string>(this.apiUrl, evento);
  }

  eliminarEvento(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}