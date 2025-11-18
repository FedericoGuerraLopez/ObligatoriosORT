export interface EventoInfo {
  id: string;
  nombre: string;
  fechaHora: string;
  aforo: number;
  costoAdicional: number;
}

export interface Ticket {
  codigoQR: string;
  tipo: string;
  fechaVisita: string;
  eventoNombre?: string;
}

export interface TicketDetallado {
  codigoQR: string;
  tipo: string;
  fechaVisita: string;
  evento?: EventoInfo;
}

export interface Atraccion {
  nombre: string;
  descripcion?: string;
  fechaVisita: string;
}

export interface Evento {
  nombre: string;
  descripcion?: string;
  fechaHora: string;
}

export interface AtraccionEvento {
  id: string;
  nombre: string;
  descripcion: string;
  tipoAtraccion: string;
  capacidadMax: number;
  edadMinima: number;
  alturaMinima: number;
  duracionMinutos: number;
  mantenimientoActivo: boolean;
}

export interface VisitaData {
  atraccionNombre?: string;
  nombre?: string;
  descripcion?: string;
  fechaHora?: string;
  fecha?: string;
}

export interface RolData {
  visita?: VisitaData[];
}

export interface EventoBackend {
  id: string;
  nombre: string;
  fechaHora: string;
  aforo: number;
  costoAdicional: number;
  atracciones: AtraccionEvento[];
}

export interface TicketResponseBackend {
  codigoQR?: string;
  tipo: string;
  fecha: string;
  evento: EventoBackend | null;
}

export interface UsuarioResponseBackend {
  nombre: string;
  apellido: string;
  email: string;
  roles: RolData[];
  tickets: TicketResponseBackend[];
}

export interface VisitaBackend {
  visitaId: string;
  usuarioId: string;
  atraccionId: string;
  fechaVisita: string;
  salio: boolean;
}
