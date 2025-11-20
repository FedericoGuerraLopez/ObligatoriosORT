import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { RankingUsuario } from '../modelos/ranking';
import { environment } from '../../../../enviroments/environment';

@Injectable({
  providedIn: 'root',
})
export class RankingService {
  private http = inject(HttpClient);
  private readonly API_URL = `${environment.apiUrl}/usuarios`;

  obtenerTop10DelDia(): Observable<RankingUsuario[]> {
    return this.http.get<RankingUsuario[]>(`${this.API_URL}/ranking-dia`);
  }
}
