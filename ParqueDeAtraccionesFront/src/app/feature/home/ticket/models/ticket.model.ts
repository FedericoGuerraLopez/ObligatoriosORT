import { EventoTematicoResponse } from '../../../../shared/eventoTematico/models/eventoTematico.models';

export interface TicketRequest {
    tipo: string;
    fechaVisita: string;
    eventoTematicoId: string | null;
}

export interface TicketResponse {
    tipo: string;
    fecha: string;
    evento: EventoTematicoResponse | null;
}