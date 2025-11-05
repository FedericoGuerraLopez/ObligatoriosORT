import { Injectable, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, tap, throwError } from 'rxjs';
import { UsuarioRequest, RegistroResponse } from '../models/usuario.models';
import { environment } from './enviroment';

@Injectable({
  providedIn: 'root'
})
export class UsuarioService {
  // URL base del backend desde el archivo de environment
  private readonly API_URL = `${environment.apiUrl}/usuarios`;
  
  // Signals para manejo de estado
  isLoading = signal(false);
  error = signal<string | null>(null);

  constructor(private http: HttpClient) {}

  registrarVisitante(data: UsuarioRequest): Observable<RegistroResponse> {
    this.isLoading.set(true);
    this.error.set(null);

    return this.http.post<RegistroResponse>(`${this.API_URL}/autoregistro`, data).pipe(
      tap(() => {
        this.isLoading.set(false);
      }),
      catchError((error: HttpErrorResponse) => {
        this.isLoading.set(false);
        
        let errorMessage = 'Ocurrió un error al registrar el usuario';
        
        // Extraer el mensaje de error del backend
        const backendError = this.extractErrorMessage(error);
        
        if (error.status === 400) {
          errorMessage = backendError || 'Datos inválidos. Verifica la información ingresada.';
        } else if (error.status === 409) {
          errorMessage = backendError || 'El email ya está registrado. Por favor usa otro.';
        } else if (error.status === 500) {
          errorMessage = backendError || 'Error en el servidor. Inténtalo más tarde.';
        } else if (error.status === 0) {
          errorMessage = 'No se pudo conectar con el servidor. Verifica tu conexión.';
        } else if (backendError) {
          errorMessage = backendError;
        }
        
        this.error.set(errorMessage);
        return throwError(() => new Error(errorMessage));
      })
    );
  }

  /**
   * Extrae el mensaje de error del HttpErrorResponse
   * Maneja diferentes formatos de respuesta del backend
   */
  private extractErrorMessage(error: HttpErrorResponse): string | null {
    // Si error.error es un string
    if (typeof error.error === 'string') {
      return error.error;
    }
    
    // Si error.error es un objeto con propiedad 'message'
    if (error.error && typeof error.error === 'object') {
      if ('message' in error.error && typeof error.error.message === 'string') {
        return error.error.message;
      }
      
      // Otros posibles campos de mensaje
      if ('error' in error.error && typeof error.error.error === 'string') {
        return error.error.error;
      }
      
      if ('title' in error.error && typeof error.error.title === 'string') {
        return error.error.title;
      }
    }
    
    // Si no se pudo extraer el mensaje
    return null;
  }
}