import { Injectable, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, tap, throwError } from 'rxjs';
import { Incidencia, IncidenciaRequest } from '../../../shared/incidencia/modelos/incidencia.models';
import { environment } from '../../../../enviroments/environment';

@Injectable({
  providedIn: 'root',
})
export class IncidenciaService {
  private readonly API_URL = `${environment.apiUrl}/incidencias`;

  isLoading = signal(false);
  error = signal<string | null>(null);

  constructor(private http: HttpClient) {}

  obtenerIncidencias(): Observable<Incidencia[]> {
    this.isLoading.set(true);
    this.error.set(null);

    return this.http.get<Incidencia[]>(this.API_URL).pipe(
      tap(() => {
        this.isLoading.set(false);
      }),
      catchError((error: HttpErrorResponse) => {
        this.isLoading.set(false);

        let errorMessage = 'Ocurrió un error al obtener las incidencias';

        const backendError = this.extractErrorMessage(error);

        if (error.status === 400) {
          errorMessage = backendError || 'Datos inválidos.';
        } else if (error.status === 401) {
          errorMessage = 'No estás autenticado. Por favor inicia sesión.';
        } else if (error.status === 403) {
          errorMessage = 'No tienes permisos para ver las incidencias.';
        } else if (error.status === 500) {
          errorMessage =
            backendError || 'Error en el servidor. Inténtalo más tarde.';
        } else if (error.status === 0) {
          errorMessage =
            'No se pudo conectar con el servidor. Verifica tu conexión.';
        } else if (backendError) {
          errorMessage = backendError;
        }

        this.error.set(errorMessage);
        return throwError(() => new Error(errorMessage));
      }),
    );
  }

  obtenerIncidencia(id: string): Observable<Incidencia> {
    this.isLoading.set(true);
    this.error.set(null);

    return this.http.get<Incidencia>(`${this.API_URL}/${id}`).pipe(
      tap(() => {
        this.isLoading.set(false);
      }),
      catchError((error: HttpErrorResponse) => {
        this.isLoading.set(false);

        let errorMessage = 'Ocurrió un error al obtener la incidencia';

        const backendError = this.extractErrorMessage(error);

        if (error.status === 404) {
          errorMessage = 'Incidencia no encontrada.';
        } else if (error.status === 401) {
          errorMessage = 'No estás autenticado. Por favor inicia sesión.';
        } else if (error.status === 500) {
          errorMessage =
            backendError || 'Error en el servidor. Inténtalo más tarde.';
        } else if (error.status === 0) {
          errorMessage =
            'No se pudo conectar con el servidor. Verifica tu conexión.';
        } else if (backendError) {
          errorMessage = backendError;
        }

        this.error.set(errorMessage);
        return throwError(() => new Error(errorMessage));
      }),
    );
  }

  crearIncidencia(data: IncidenciaRequest): Observable<string> {
    this.isLoading.set(true);
    this.error.set(null);

    return this.http.post<string>(this.API_URL, data).pipe(
      tap(() => {
        this.isLoading.set(false);
      }),
      catchError((error: HttpErrorResponse) => {
        this.isLoading.set(false);

        let errorMessage = 'Ocurrió un error al crear la incidencia';

        const backendError = this.extractErrorMessage(error);

        if (error.status === 400) {
          errorMessage =
            backendError ||
            'Datos inválidos. Verifica la información ingresada.';
        } else if (error.status === 401) {
          errorMessage = 'No estás autenticado. Por favor inicia sesión.';
        } else if (error.status === 403) {
          errorMessage = 'No tienes permisos para crear incidencias.';
        } else if (error.status === 500) {
          errorMessage =
            backendError || 'Error en el servidor. Inténtalo más tarde.';
        } else if (error.status === 0) {
          errorMessage =
            'No se pudo conectar con el servidor. Verifica tu conexión.';
        } else if (backendError) {
          errorMessage = backendError;
        }

        this.error.set(errorMessage);
        return throwError(() => new Error(errorMessage));
      }),
    );
  }

  eliminarIncidencia(id: string): Observable<void> {
    this.isLoading.set(true);
    this.error.set(null);

    return this.http.delete<void>(`${this.API_URL}/${id}`).pipe(
      tap(() => {
        this.isLoading.set(false);
      }),
      catchError((error: HttpErrorResponse) => {
        this.isLoading.set(false);

        let errorMessage = 'Ocurrió un error al eliminar la incidencia';

        const backendError = this.extractErrorMessage(error);

        if (error.status === 404) {
          errorMessage = 'Incidencia no encontrada.';
        } else if (error.status === 401) {
          errorMessage = 'No estás autenticado. Por favor inicia sesión.';
        } else if (error.status === 403) {
          errorMessage = 'No tienes permisos para eliminar incidencias.';
        } else if (error.status === 500) {
          errorMessage =
            backendError || 'Error en el servidor. Inténtalo más tarde.';
        } else if (error.status === 0) {
          errorMessage =
            'No se pudo conectar con el servidor. Verifica tu conexión.';
        } else if (backendError) {
          errorMessage = backendError;
        }

        this.error.set(errorMessage);
        return throwError(() => new Error(errorMessage));
      }),
    );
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
