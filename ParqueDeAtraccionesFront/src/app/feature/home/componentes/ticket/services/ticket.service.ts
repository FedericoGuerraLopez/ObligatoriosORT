import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../../enviroments/environment';
import { TicketRequest, TicketResponse } from '../models/ticket.model';

@Injectable({
  providedIn: 'root',
})
export class TicketService {
  private apiUrl = `${environment.apiUrl}/tickets`;
  tickets = signal<TicketResponse[]>([]);
  isLoading = signal<boolean>(false);
  error = signal<string | null>(null);

  constructor(private http: HttpClient) {}

  crearTicket(ticket: TicketRequest): Observable<string> {
    return this.http.post<string>(this.apiUrl, ticket);
  }

  obtenerTickets(): Observable<TicketResponse[]> {
    return this.http.get<TicketResponse[]>(this.apiUrl);
  }

  obtenerTicketPorQr(qrTicket: string): Observable<TicketResponse> {
    return this.http.get<TicketResponse>(`${this.apiUrl}/${qrTicket}`);
  }

  cargarTickets(): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.obtenerTickets().subscribe({
      next: (tickets) => {
        this.tickets.set(tickets);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.error.set('Error al cargar los tickets');
        this.isLoading.set(false);
      },
    });
  }
}
