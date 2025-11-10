export interface Atraccion {
    nombre: string;
    descripcion: string;
    tipo: string;
    edadMinima: number;
    capacidadMaxima: number;
    aforoActual?: number;
    cantIncidencias?: number;
}