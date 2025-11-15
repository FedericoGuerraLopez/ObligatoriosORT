export interface EstrategiaResponse {
  id: string;
  nombre: string;
  puntos?: number;
}

export interface EstrategiaRequest {
  tipoEstrategia: string;
  pluginTypeFullName?: string; 
  atraccionesIds?: string[];
  puntosBonificacion?: number;
  ventanaMinutos?: number;
}

export interface EstrategiaTipo {
  tipo: string;
  nombre: string;
  descripcion: string;
  esPlugin?: boolean;
  typeFullName?: string;
}

export interface PluginInfo {
  nombre: string;
  typeFullName: string;
}