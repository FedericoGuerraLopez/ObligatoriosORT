import { Injectable, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, tap, throwError } from 'rxjs';
import { LoginResponse, UsuarioLoginRequest } from '../../../shared/usuario/models/usuario.models';
import { environment } from '../../../shared/enviroment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly API_URL = `${environment.apiUrl}/sesiones`;
  
  isLoading = signal(false);
  error = signal<string | null>(null);

  constructor(private http: HttpClient) {}

  login(data : UsuarioLoginRequest): Observable<LoginResponse>{
    this.isLoading.set(true);
    this.error.set(null);

    return this.http.post<LoginResponse>(`${this.API_URL}`, data).pipe(
      tap(() => {
        this.isLoading.set(false);
      }),
      catchError((error: HttpErrorResponse) => {
        this.isLoading.set(false);
        
        let errorMessage = 'OcurriÃ³ un error iniciar sesiÃ³n';
        
        const backendError = this.extractErrorMessage(error);
        
        if (error.status === 400) {
          errorMessage = backendError || 'Datos invÃ¡lidos. Verifica la informaciÃ³n ingresada.';
        } else if (error.status === 409) {
          errorMessage = backendError || '';
        } else if (error.status === 500) {
          errorMessage = backendError || 'Error en el servidor. IntÃ©ntalo mÃ¡s tarde.';
        } else if (error.status === 0) {
          errorMessage = 'No se pudo conectar con el servidor. Verifica tu conexiÃ³n.';
        } else if (backendError) {
          errorMessage = backendError;
        }
        
        this.error.set(errorMessage);
        return throwError(() => new Error(errorMessage));
      })
    );
  }

  isUserLogged(): boolean {
    const token = localStorage.getItem('sessionString');
    return token !== null && token !== undefined && token.length > 0;
  }

  getToken(): string | null {
    return localStorage.getItem('sessionString');
  }

  logout(): void {
    localStorage.removeItem('sessionString');
    localStorage.removeItem('usuarioId');
    localStorage.removeItem('userRoles');
  }

  private extractErrorMessage(error: HttpErrorResponse): string | null {
    if (typeof error.error === 'string') {
      return error.error;
    }
    
    if (error.error && typeof error.error === 'object') {
      if ('message' in error.error && typeof error.error.message === 'string') {
        return error.error.message;
      }
      
      if ('error' in error.error && typeof error.error.error === 'string') {
        return error.error.error;
      }
      
      if ('title' in error.error && typeof error.error.title === 'string') {
        return error.error.title;
      }
    }
    
    return null;
  }
}