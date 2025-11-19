export interface RolRequest {
  Nombre: string;
  Fecha: string | null;
  NivelMembresia: string | null;
}

export interface UsuarioRequest {
  nombre: string;
  apellido: string;
  email: string;
  contrasena: string;
  roles: RolRequest[];
  ticketsIds: string[] | null;
}

export interface UsuarioLoginRequest {
  Correo: string;
  Contrasena: string;
}

export interface RegistroResponse {
  id: string;
}

export interface LoginResponse {
  usuarioId: string;
  sessionString: string;
  roles: string[];
}

export type NivelMembresia = 'Basica' | 'Premium' | 'VIP';

export interface VisitaUsuario {
  visitaId: string;
  usuarioId: string;
  atraccionId: string;
  atraccionNombre?: string;
  fechaVisita: string;
  fechaHora?: string;
  salio: boolean;
  descripcion?: string;
  nombre?: string;
}

export interface RolResponse {
  nombre: string;
  fechaNacimiento?: string;
  membresia?: string;
  visita?: VisitaUsuario[];
  puntuacion?: number;
  Puntuacion?: number;
}

export interface EventoTicketResponse {
  id: string;
  nombre: string;
  fechaHora: string;
  aforo: number;
  costoAdicional: number;
}

export interface TicketResponse {
  tipo: string;
  fecha: string;
  evento?: EventoTicketResponse;
}

export interface UsuarioResponse {
  nombre: string;
  apellido: string;
  email: string;
  roles: RolResponse[];
  tickets: TicketResponse[];
  visitas: VisitaUsuario[];
}

export interface Usuario {
  nombre: string;
  apellido: string;
  email: string;
  edad?: number;
  rol: string;
  roles?: string[];
  membership?: string;
  puntuacion?: number;
  fechaNacimiento?: Date;
  cantidadTickets?: number;
  cantidadEventos?: number;
  cantidadAtracciones?: number;
}
