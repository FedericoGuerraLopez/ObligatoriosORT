export interface CrearVisitaRequest {
  usuarioId: string;
  atraccionId: string;
  fecha: string;
}

export interface Usuario {
  id: string;
  nombre: string;
  apellido: string;
  email: string;
}

export interface Atraccion {
  id: string;
  nombre: string;
  descripcion: string;
  edadMinima: number;
}