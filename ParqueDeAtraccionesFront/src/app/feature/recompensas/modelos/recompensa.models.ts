export type NivelMembresia = 'Ninguno' | 'Estándar' | 'Premium' | 'VIP';

export interface Recompensa {
  id: string;
  nombre: string;
  descripcion: string;
  costoPuntos: number;
  cantidadDisponible: number;
  nivelMembresiaRequerido: string | null;
}

export interface CrearRecompensaRequest {
  nombre: string;
  descripcion: string;
  costoPuntos: number;
  cantidadDisponible: number;
  nivelMembresiaRequerido?: string | null;
}

export interface CanjeRequest {
  usuarioId: string;
}
