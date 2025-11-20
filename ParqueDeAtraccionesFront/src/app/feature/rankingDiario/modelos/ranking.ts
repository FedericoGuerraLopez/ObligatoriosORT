export interface RankingUsuario {
  id: string;
  nombre: string;
  apellido: string;
  email: string;
  puntos: number;
  fechaNacimiento: string;
  roles: string[];
}

export interface RankingDiario {
  fecha: Date;
  usuarios: RankingUsuario[];
}
