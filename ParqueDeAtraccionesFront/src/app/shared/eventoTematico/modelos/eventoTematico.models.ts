import { AtraccionResponse } from '../../atraccion/modelos/atraccion.models';

export interface EventoTematicoRequest {
  nombre: string;
  fechaHora: string;
  aforo: number;
  costoAdicional: number;
  atraccionesIds: string[];
}

export interface EventoTematicoResponse {
  id: string;
  nombre: string;
  fechaHora: string;
  aforo: number;
  costoAdicional: number;
  atracciones: AtraccionResponse[];
}
