interface EventoInfo {
  id: string;
  nombre: string;
  fechaHora: string;
  aforo: number;
  costoAdicional: number;
}

interface Ticket {
  codigoQR: string;
  tipo: string;
  fechaVisita: string;
  eventoNombre?: string;
}

interface TicketDetallado {
  codigoQR: string;
  tipo: string;
  fechaVisita: string;
  evento?: EventoInfo;
}

interface Atraccion {
  nombre: string;
  descripcion?: string;
  fechaVisita: string;
}

interface Evento {
  nombre: string;
  descripcion?: string;
  fechaHora: string;
}

interface AtraccionEvento {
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

interface VisitaData {
  atraccionNombre?: string;
  nombre?: string;
  descripcion?: string;
  fechaHora?: string;
  fecha?: string;
}

interface RolData {
  visita?: VisitaData[];
}

interface EventoBackend {
  id: string;
  nombre: string;
  fechaHora: string;
  aforo: number;
  costoAdicional: number;
  atracciones: AtraccionEvento[];
}

interface TicketResponseBackend {
  codigoQR?: string;
  tipo: string;
  fecha: string;
  evento: EventoBackend | null;
}

interface UsuarioResponseBackend {
  nombre: string;
  apellido: string;
  email: string;
  roles: RolData[];
  tickets: TicketResponseBackend[];
}

interface VisitaBackend {
  visitaId: string;
  usuarioId: string;
  atraccionId: string;
  fechaVisita: string;
  salio: boolean;
}
