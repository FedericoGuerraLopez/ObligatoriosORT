export interface Incidencia {
  id: string;
  nombre: string;
  descripcion: string;
  fechaHoraInicio: Date | string;
  duracionMinutos: number;
  atraccionId: string;
  fechaHoraFin: Date | string;
}

export interface IncidenciaRequest {
  nombre: string;
  descripcion: string;
  fechaHoraInicio: Date | string;
  duracionMinutos: number;
  atraccionId: string;
}
