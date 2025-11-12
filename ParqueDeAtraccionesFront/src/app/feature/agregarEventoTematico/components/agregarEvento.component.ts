import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { EventosService } from '../../home/EventosEspeciales/services/eventosTematicos.service';
import { AtraccionService } from '../../home/atracciones/services/atraccion.service';
import { EventoTematicoRequest } from '../../../shared/eventoTematico/models/eventoTematico.models';
import { AtraccionResponse } from '../../../shared/atraccion/models/atraccion.models';

@Component({
  selector: 'app-agregar-evento',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './agregarEvento.component.html',
  styleUrl: './agregarEvento.component.css'
})
export class AgregarEventoComponent implements OnInit {
  private fb = inject(FormBuilder);
  private eventosService = inject(EventosService);
  private atraccionService = inject(AtraccionService);
  private router = inject(Router);

  eventoForm!: FormGroup;
  atracciones = signal<AtraccionResponse[]>([]);
  atraccionesSeleccionadas = signal<string[]>([]);
  isSubmitting = signal(false);
  errorMessage = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  ngOnInit() {
    this.eventoForm = this.fb.group({
      nombre: ['', [Validators.required, Validators.minLength(3)]],
      fechaHora: ['', Validators.required],
      aforo: [1, [Validators.required, Validators.min(1)]],
      costoAdicional: [1, [Validators.required, Validators.min(1)]]
    });

    this.cargarAtracciones();
  }

  cargarAtracciones(): void {
    this.atraccionService.obtenerAtracciones().subscribe({
      next: (atracciones) => {
        this.atracciones.set(atracciones);
      },
      error: (err) => {
        console.error('Error al cargar atracciones:', err);
        this.errorMessage.set('Error al cargar las atracciones disponibles');
      }
    });
  }

  toggleAtraccion(atraccionId: string): void {
    const seleccionadas = this.atraccionesSeleccionadas();
    const index = seleccionadas.indexOf(atraccionId);
    
    if (index > -1) {
      this.atraccionesSeleccionadas.set(
        seleccionadas.filter(id => id !== atraccionId)
      );
    } else {
      this.atraccionesSeleccionadas.set([...seleccionadas, atraccionId]);
    }
  }

  isAtraccionSeleccionada(atraccionId: string): boolean {
    return this.atraccionesSeleccionadas().includes(atraccionId);
  }

  onSubmit(): void {
    if (this.eventoForm.invalid) {
      this.errorMessage.set('Por favor, completa todos los campos requeridos correctamente');
      return;
    }

    if (this.atraccionesSeleccionadas().length === 0) {
      this.errorMessage.set('Debes seleccionar al menos una atracción');
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const formValue = this.eventoForm.value;
    const fechaHoraISO = new Date(formValue.fechaHora).toISOString();

    const eventoRequest: EventoTematicoRequest = {
      nombre: formValue.nombre,
      fechaHora: fechaHoraISO,
      aforo: Number(formValue.aforo),
      costoAdicional: Number(formValue.costoAdicional),
      atraccionesIds: this.atraccionesSeleccionadas()
    };

    console.log('Enviando evento:', eventoRequest);

    this.eventosService.crearEvento(eventoRequest).subscribe({
      next: (response) => {
        console.log('Evento creado exitosamente:', response);
        this.successMessage.set('¡Evento temático creado exitosamente!');
        this.isSubmitting.set(false);
        
        setTimeout(() => {
          this.router.navigate(['/home']);
        }, 2000);
      },
      error: (err) => {
        console.error('Error al crear evento:', err);
        this.errorMessage.set(err.error?.message || 'Error al crear el evento temático');
        this.isSubmitting.set(false);
      }
    });
  }

  cancelar(): void {
    this.router.navigate(['/home']);
  }
}