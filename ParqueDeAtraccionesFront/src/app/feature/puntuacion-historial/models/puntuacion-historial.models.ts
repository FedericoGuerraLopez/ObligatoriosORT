
export interface PuntuacionHistorial {
  fechaHora: string;
  origen: string;
  detalle: string;
  puntos: number;
  estrategia: string;
}

export interface SaldoResponse {
  usuarioId: string;
  total: number;
}
