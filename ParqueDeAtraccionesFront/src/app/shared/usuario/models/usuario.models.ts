export interface RolRequest {
  nombre: string;
  fecha: string | null;
  nivelMembresia: string | null;
}

export interface UsuarioRequest {
  nombre: string;
  apellido: string;
  email: string;
  contrasena: string;
  roles: RolRequest[];
  ticketsIds: string[] | null;
}

export interface RegistroResponse {
  id: string;
}

export type NivelMembresia = 'Basica' | 'Premium' | 'VIP';