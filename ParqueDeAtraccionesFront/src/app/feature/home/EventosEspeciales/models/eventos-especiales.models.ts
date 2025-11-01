export interface EventoEspecial {
  titulo: string;
  fecha: Date | string;
  hora: string;
  aforo: number;
  costoAdicional: number;
  atraccionesIncluidas: string[]; 
}
