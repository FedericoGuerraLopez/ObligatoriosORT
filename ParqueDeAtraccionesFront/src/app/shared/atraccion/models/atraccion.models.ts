export interface AtraccionRequest {
    nombre: string;
    descripcion: string;
    tipo: string;
    edadMinima: number;
    capacidadMaxima: number;
    aforoActual?: number;
    cantIncidencias?: number;
}

export interface AtraccionResponse {
    id: string;
    nombre: string;
    descripcion: string;
    tipo: string;
    edadMinima: number;
    capacidadMaxima: number;
    aforoActual?: number;
    cantIncidencias?: number;
}

export type Atraccion = AtraccionResponse;