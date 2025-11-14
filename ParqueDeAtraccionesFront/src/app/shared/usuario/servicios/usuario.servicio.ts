import { Injectable, signal, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, tap, throwError, map } from 'rxjs';
import {
  UsuarioRequest,
  RegistroResponse,
  UsuarioResponse,
  Usuario,
} from '../models/usuario.models';
import { environment } from '../../enviroment';

@Injectable({
  providedIn: 'root',
})
export class UsuarioService {
  private readonly API_URL = `${environment.apiUrl}/usuarios`;

  isLoading = signal(false);
  error = signal<string | null>(null);

  constructor(private http: HttpClient) {}

  registrarVisitante(data: UsuarioRequest): Observable<RegistroResponse> {
    this.isLoading.set(true);
    this.error.set(null);

    return this.http
      .post<RegistroResponse>(`${this.API_URL}/autoregistro`, data)
      .pipe(
        tap(() => {
          this.isLoading.set(false);
        }),
        catchError((error: HttpErrorResponse) => {
          this.isLoading.set(false);

          let errorMessage = 'Ocurrió un error al registrar el usuario';

          const backendError = this.extractErrorMessage(error);

          if (error.status === 400) {
            errorMessage =
              backendError ||
              'Datos inválidos. Verifica la información ingresada.';
          } else if (error.status === 409) {
            errorMessage =
              backendError ||
              'El email ya está registrado. Por favor usa otro.';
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

  obtenerUsuarios(): Observable<Usuario[]> {
    this.isLoading.set(true);
    this.error.set(null);

    return this.http.get<UsuarioResponse[]>(this.API_URL).pipe(
      map((usuarios) => {
        console.log('UsuarioResponse del backend (RAW):', usuarios);
        return usuarios.map((u) => this.procesarUsuario(u));
      }),
      tap((usuariosProcesados) => {
        console.log('Usuarios procesados:', usuariosProcesados);
        this.isLoading.set(false);
      }),
      catchError((error: HttpErrorResponse) => {
        this.isLoading.set(false);

        let errorMessage = 'Ocurrió un error al obtener los usuarios';

        const backendError = this.extractErrorMessage(error);

        if (error.status === 401) {
          errorMessage = 'No tienes autorización para ver esta información.';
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

    obtenerUsuarioPorId(usuarioId: string): Observable<Usuario> {
    this.isLoading.set(true);
    this.error.set(null);

    return this.http.get<UsuarioResponse>(`${this.API_URL}/${usuarioId}`).pipe(
      map((usuarioResponse) => {
        console.log('UsuarioResponse del backend (RAW):', usuarioResponse);
        return this.procesarUsuario(usuarioResponse);
      }),
      tap((usuarioProcesado) => {
        console.log('Usuario procesado:', usuarioProcesado);
        this.isLoading.set(false);
      }),
      catchError((error: HttpErrorResponse) => {
        this.isLoading.set(false);

        let errorMessage = 'Ocurrió un error al obtener el usuario';

        const backendError = this.extractErrorMessage(error);

        if (error.status === 401) {
          errorMessage = 'No tienes autorización para ver esta información.';
        } else if (error.status === 404) {
          errorMessage = 'Usuario no encontrado.';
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

  private procesarUsuario(usuarioResponse: UsuarioResponse): Usuario {
    const usuario: Usuario = {
      nombre: usuarioResponse.nombre || '',
      apellido: usuarioResponse.apellido || '',
      email: usuarioResponse.email || '',
      rol: 'Sin roles',
      roles: [],
      cantidadTickets: 0,
      cantidadEventos: 0,
      cantidadAtracciones: 0,
    };

    // Procesar tickets
    if (usuarioResponse.tickets && Array.isArray(usuarioResponse.tickets)) {
      usuario.cantidadTickets = usuarioResponse.tickets.length;
    }

    if (usuarioResponse.roles && usuarioResponse.roles.length > 0) {
      const rolesArray: string[] = [];

      usuarioResponse.roles.forEach((rolResponse) => {
        if (rolResponse.nombre.toLowerCase().includes('visitante')) {
          rolesArray.push('Visitante');
          const fechaNac = new Date(rolResponse.fechaNacimiento!);
          usuario.fechaNacimiento = fechaNac;
          usuario.edad = this.calcularEdad(fechaNac);
          usuario.membership = rolResponse.membresia;
          usuario.puntuacion = rolResponse.puntuacion;
          
          // Procesar visitas si existen
          if (rolResponse.visita && Array.isArray(rolResponse.visita)) {
            usuario.cantidadAtracciones = rolResponse.visita.length;
          }
        } else if (rolResponse.nombre.toLowerCase().includes('administrador')) {
          rolesArray.push('Administrador');
        } else if (rolResponse.nombre.toLowerCase().includes('operador')) {
          rolesArray.push('Operador');
        } else {
          rolesArray.push(rolResponse.nombre);
        }
      });

      usuario.roles = rolesArray;
      usuario.rol = rolesArray.join(', ');
    }

    return usuario;
  }

  private calcularEdad(fechaNacimiento: Date): number {
    const hoy = new Date();
    let edad = hoy.getFullYear() - fechaNacimiento.getFullYear();
    const mes = hoy.getMonth() - fechaNacimiento.getMonth();

    if (mes < 0 || (mes === 0 && hoy.getDate() < fechaNacimiento.getDate())) {
      edad--;
    }

    return edad;
  }

  static inject(): UsuarioService {
    const http = inject(HttpClient);
    return new UsuarioService(http);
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

  crearUsuario(data: UsuarioRequest): Observable<RegistroResponse> {
    this.isLoading.set(true);
    this.error.set(null);

    return this.http
      .post<RegistroResponse>(this.API_URL, data)
      .pipe(
        tap(() => {
          this.isLoading.set(false);
        }),
        catchError((error: HttpErrorResponse) => {
          this.isLoading.set(false);

          let errorMessage = 'Ocurrió un error al crear el usuario';

          const backendError = this.extractErrorMessage(error);

          if (error.status === 400) {
            errorMessage =
              backendError ||
              'Datos inválidos. Verifica la información ingresada.';
          } else if (error.status === 409) {
            errorMessage =
              backendError ||
              'El email ya está registrado. Por favor usa otro.';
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

  actualizarUsuario(usuarioId: string, data: UsuarioRequest): Observable<RegistroResponse> {
    this.isLoading.set(true);
    this.error.set(null);

    return this.http
      .put<RegistroResponse>(`${this.API_URL}/${usuarioId}`, data)
      .pipe(
        tap(() => {
          this.isLoading.set(false);
        }),
        catchError((error: HttpErrorResponse) => {
          this.isLoading.set(false);

          let errorMessage = 'Ocurrió un error al actualizar el usuario';

          const backendError = this.extractErrorMessage(error);

          if (error.status === 400) {
            errorMessage =
              backendError ||
              'Datos inválidos. Verifica la información ingresada.';
          } else if (error.status === 404) {
            errorMessage =
              backendError || 'Usuario no encontrado.';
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
}
