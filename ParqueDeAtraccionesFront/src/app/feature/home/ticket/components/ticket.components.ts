import { Component, computed, effect, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

type EventoEspecial = {
  id: string;
  titulo: string;
  fecha: string;
  hora: string;
  aforo: number;
  vendidos: number;
};

const EVENTOS: EventoEspecial[] = [
  { id: 'ev-1', titulo: 'Noche de Luces y Música', fecha: '2025-12-15', hora: '20:30', aforo: 300, vendidos: 120 },
  { id: 'ev-2', titulo: 'Mañana Familiar',          fecha: '2025-11-22', hora: '10:00', aforo: 500, vendidos: 480 },
  { id: 'ev-3', titulo: 'After Office Riders',      fecha: '2025-12-02', hora: '19:00', aforo: 180, vendidos: 90  },
];

type TipoEntrada = 'general' | 'evento';

@Component({
  selector: 'app-ticket',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './ticket.components.html',
  styleUrls: ['./ticket.components.css']
})
export class TicketComponent {
  hoy = new Date().toISOString().slice(0, 10);

  eventos = signal<EventoEspecial[]>(EVENTOS);
  selectedEvento = signal<EventoEspecial | null>(null);
  compraOk = signal<string | null>(null);
  errorMsg  = signal<string | null>(null);

  form: FormGroup<{
    fecha: any;
    tipo: any;
    eventoId: any;
  }>;

  restantes = computed(() => {
    const id = this.form?.controls.eventoId.value;
    const ev = this.eventos().find(e => e.id === id);
    return ev ? Math.max(0, ev.aforo - ev.vendidos) : 0;
  });

  constructor(private fb: FormBuilder) {
    this.form = this.fb.nonNullable.group({
      fecha: ['', Validators.required],
      tipo: ['general' as TipoEntrada, Validators.required],
      eventoId: ['']
    });

    this.form.controls.eventoId.disable({ emitEvent: false });

    effect(() => {
      const tipo = this.form.controls.tipo.value;
      const eventoCtrl = this.form.controls.eventoId;

      if (tipo === 'evento') {
        eventoCtrl.enable({ emitEvent: false });
        eventoCtrl.setValidators([Validators.required]);
      } else {
        eventoCtrl.setValue('', { emitEvent: false });
        eventoCtrl.clearValidators();
        eventoCtrl.disable({ emitEvent: false });
        this.selectedEvento.set(null);
      }
      eventoCtrl.updateValueAndValidity({ emitEvent: false });
    });

    // Suscripción a cambios de eventoId
    this.form.controls.eventoId.valueChanges.subscribe((id: string) => {
      const ev = this.eventos().find(e => e.id === id) ?? null;
      this.selectedEvento.set(ev);
      this.errorMsg.set(null);
    });
  }

  comprar() {
  this.compraOk.set(null);
  this.errorMsg.set(null);

  if (this.form.invalid) {
    this.errorMsg.set('Por favor, completa todos los campos requeridos.');
    return;
  }

  const tipo = this.form.controls.tipo.value;

  if (tipo === 'evento') {
    const eventoId = this.form.controls.eventoId.value;
    const evento = this.eventos().find(e => e.id === eventoId);

    if (!evento) {
      this.errorMsg.set('Evento no encontrado.');
      return;
    }

    const disponibles = evento.aforo - evento.vendidos;
    if (disponibles <= 0) {
      this.errorMsg.set('Lo sentimos, este evento está agotado.');
      return;
    }

    this.eventos.update(evs => 
      evs.map(e => 
        e.id === eventoId 
          ? { ...e, vendidos: e.vendidos + 1 } 
          : e
      )
    );

    this.compraOk.set(
      `✅ Entrada comprada para "${evento.titulo}" el ${evento.fecha} a las ${evento.hora}. ID: ${this.generarGuid()}`
    );
  } else {
    const fecha = this.form.controls.fecha.value;
    this.compraOk.set(
      `✅ Entrada general comprada para el ${fecha}. ID: ${this.generarGuid()}`
    );
  }

  // Resetear el formulario
  this.form.reset({
    fecha: '',
    tipo: 'general' as TipoEntrada,
    eventoId: ''
  });
}

private generarGuid(): string {
  return 'ticket-' + Math.random().toString(36).substring(2, 9);
}
}