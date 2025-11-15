// src/app/feature/visitas/models/visita.models.ts

export interface CrearVisitaRequest {
  usuarioId: string;
  atraccionId: string;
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

export interface Visita {
  visitaId: string;
  usuarioId: string;
  atraccionId: string;
  fechaVisita: string;
  salio: boolean;
}
