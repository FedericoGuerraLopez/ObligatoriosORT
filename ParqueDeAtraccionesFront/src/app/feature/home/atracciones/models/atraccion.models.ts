export interface Atraccion{
    nombre: string;
    descripcion: string;
    tipo: 'Montaña rusa' | 'Simulador' | 'Espectáculo' | 'Zona interactiva';
    edadMinima: number;
    capacidadMaxima: number;
};