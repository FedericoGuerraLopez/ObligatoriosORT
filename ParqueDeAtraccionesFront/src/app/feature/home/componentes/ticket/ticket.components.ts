import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { EventosService } from '../EventosEspeciales/services/eventosTematicos.service';
import { TicketService } from './services/ticket.service';
import { EventoTematicoResponse } from '../../../../shared/eventoTematico/modelos/eventoTematico.models';
import { TicketRequest } from './models/ticket.model'; 
import { RoleService } from '../../../../shared/Rol/servicios/Rol.service';
import { FechaHoraService } from '../../../fecha-hora/servicios/fechaHora.servicio';

type TipoEntrada = 'General' | 'Evento Especial';

interface TicketFormControls {
  fecha: FormControl<string>;
  tipo: FormControl<TipoEntrada>;
  eventoId: FormControl<string>;
}

@Component({
  selector: 'app-ticket',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './ticket.components.html',
  styleUrls: ['./ticket.components.css'],
})
export class TicketComponent implements OnInit {
  private eventosService = inject(EventosService);
  private ticketService = inject(TicketService);
  private fb = inject(FormBuilder);
  private roleService = inject(RoleService);
  private fechaHoraService = inject(FechaHoraService);

  hoy = signal<string>('');

  eventos = computed(() => this.eventosService.eventos());
  selectedEvento = signal<EventoTematicoResponse | null>(null);
  compraOk = signal<string | null>(null);
  errorMsg = signal<string | null>(null);
  comprando = signal<boolean>(false);
  esVisitante = signal<boolean>(false);

  form: FormGroup<TicketFormControls>;

  restantes = computed(() => {
    const id = this.form?.controls.eventoId.value;
    const ev = this.eventos().find((e) => e.id === id);
    return ev ? Math.max(0, ev.aforo) : 0;
  });

  constructor() {
    this.form = this.fb.nonNullable.group({
      fecha: ['', Validators.required],
      tipo: ['General' as TipoEntrada, Validators.required],
      eventoId: [''],
    });

    this.form.controls.eventoId.disable({ emitEvent: false });

    this.form.controls.tipo.valueChanges.subscribe((tipo: TipoEntrada) => {
      const eventoCtrl = this.form.controls.eventoId;
      const fechaCtrl = this.form.controls.fecha;

      if (tipo === 'Evento Especial') {
        eventoCtrl.enable({ emitEvent: false });
        eventoCtrl.setValidators([Validators.required]);
        fechaCtrl.clearValidators();
        fechaCtrl.disable({ emitEvent: false });
        fechaCtrl.updateValueAndValidity({ emitEvent: false });
      } else {
        eventoCtrl.setValue('', { emitEvent: false });
        eventoCtrl.clearValidators();
        eventoCtrl.disable({ emitEvent: false });
        this.selectedEvento.set(null);
        fechaCtrl.enable({ emitEvent: false });
        fechaCtrl.setValidators([Validators.required]);
        fechaCtrl.updateValueAndValidity({ emitEvent: false });
      }
      eventoCtrl.updateValueAndValidity({ emitEvent: false });
    });

    this.form.controls.eventoId.valueChanges.subscribe((id: string) => {
      const ev = this.eventos().find((e) => e.id === id) ?? null;
      this.selectedEvento.set(ev);
      this.errorMsg.set(null);
    });
  }

  ngOnInit(): void {
    this.verificarRolVisitante();
    this.eventosService.cargarEventos();
    this.cargarFechaSistema();
  }

  private cargarFechaSistema(): void {
    this.fechaHoraService.obtener().subscribe({
      next: (res) => {
        const fechaSistema = new Date(res.fechaHora);
        const year = fechaSistema.getFullYear();
        const month = String(fechaSistema.getMonth() + 1).padStart(2, '0');
        const day = String(fechaSistema.getDate()).padStart(2, '0');
        this.hoy.set(`${year}-${month}-${day}`);
      },
      error: () => {
        const now = new Date();
        const year = now.getFullYear();
        const month = String(now.getMonth() + 1).padStart(2, '0');
        const day = String(now.getDate()).padStart(2, '0');
        this.hoy.set(`${year}-${month}-${day}`);
      },
    });
  }

  private verificarRolVisitante(): void {
    this.esVisitante.set(this.roleService.esVisitante());
  }

  comprar() {
    this.compraOk.set(null);
    this.errorMsg.set(null);

    const tipo = this.form.controls.tipo.value;

    if (tipo === 'Evento Especial') {
      if (!this.form.controls.eventoId.value) {
        this.errorMsg.set('Por favor, selecciona un evento.');
        return;
      }
    } else {
      if (!this.form.controls.fecha.value) {
        this.errorMsg.set('Por favor, selecciona una fecha.');
        return;
      }
    }

    this.comprando.set(true);

    let ticketRequest: TicketRequest;

    if (tipo === 'Evento Especial') {
      const eventoId = this.form.controls.eventoId.value;
      const evento = this.eventos().find((e) => e.id === eventoId);

      if (!evento) {
        this.errorMsg.set('Evento no encontrado.');
        this.comprando.set(false);
        return;
      }

      const fechaEventoStr = evento.fechaHora.split('T')[0];
      const fechaEvento = new Date(fechaEventoStr + 'T12:00:00').toISOString();

      ticketRequest = {
        tipo: tipo,
        fechaVisita: fechaEvento,
        eventoTematicoId: eventoId,
      };
    } else {
      const fechaValue = this.form.controls.fecha.value;
      const fechaISO = new Date(fechaValue + 'T12:00:00').toISOString();

      ticketRequest = {
        tipo: tipo,
        fechaVisita: fechaISO,
        eventoTematicoId: null,
      };
    }

    this.ticketService.crearTicket(ticketRequest).subscribe({
      next: (qrCode) => {

        if (tipo === 'Evento Especial') {
          const evento = this.eventos().find(
            (e) => e.id === this.form.controls.eventoId.value,
          );
          this.compraOk.set(
            ` Entrada comprada para "${evento?.nombre}" el ${new Date(evento!.fechaHora).toLocaleDateString()}. Código QR: ${qrCode}`,
          );
        } else {
          const fecha = this.form.controls.fecha.value;
          this.compraOk.set(
            ` Entrada general comprada para el ${fecha}. Código QR: ${qrCode}`,
          );
        }
        this.form.reset({
          fecha: '',
          tipo: 'General' as TipoEntrada,
          eventoId: '',
        });

        this.comprando.set(false);
      },
      error: (err) => {
        this.errorMsg.set(
          'Error al crear el ticket. Por favor, intenta nuevamente.',
        );
        this.comprando.set(false);
      },
    });
  }
}
