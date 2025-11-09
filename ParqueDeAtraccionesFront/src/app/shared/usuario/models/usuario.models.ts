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