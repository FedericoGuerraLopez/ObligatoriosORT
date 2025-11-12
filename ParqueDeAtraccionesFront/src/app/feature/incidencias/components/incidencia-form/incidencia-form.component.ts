import { Component, EventEmitter, Output, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { IncidenciaService } from '../../services/incidencia.service';
import { IncidenciaRequest } from '../../models/incidencia.models';

@Component({
  selector: 'app-incidencia-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './incidencia-form.component.html',
  styleUrls: ['./incidencia-form.component.css']
})
export class IncidenciaFormComponent {
  @Output() incidenciaCreada = new EventEmitter<void>();

  showForm = signal(false);
  successMessage = signal<string | null>(null);
  errorMessage = signal<string | null>(null);

  form;

  constructor(
    private fb: FormBuilder,
    public incidenciaService: IncidenciaService
  ) {
    this.form = this.fb.group({
      nombre: this.fb.control('', {
        validators: [Validators.required, Validators.minLength(3)],
        nonNullable: true
      }),
      descripcion: this.fb.control('', {
        validators: [Validators.required, Validators.minLength(10)],
        nonNullable: true
      }),
      duracionMinutos: this.fb.control(30, {
        validators: [Validators.required, Validators.min(1), Validators.max(1440)],
        nonNullable: true
      }),
      fechaHoraInicio: this.fb.control('', {
        validators: [Validators.required],
        nonNullable: true
      }),
      atraccionId: this.fb.control('', {
        validators: [Validators.required],
        nonNullable: true
      })
    });
  }

  toggleForm(): void {
    this.showForm.set(!this.showForm());
    if (this.showForm()) {
      this.resetMessages();
      this.form.reset({
        nombre: '',
        descripcion: '',
        duracionMinutos: 30,
        fechaHoraInicio: this.getDefaultDateTime(),
        atraccionId: ''
      });
    }
  }

  async onSubmit(): Promise<void> {
    this.resetMessages();

    if (this.form.invalid || this.incidenciaService.isLoading()) return;

    try {
      const formData = this.form.getRawValue();

      const incidenciaData: IncidenciaRequest = {
        nombre: formData.nombre,
        descripcion: formData.descripcion,
        duracionMinutos: formData.duracionMinutos,
        fechaHoraInicio: new Date(formData.fechaHoraInicio).toISOString(),
        atraccionId: formData.atraccionId
      };

      this.incidenciaService.crearIncidencia(incidenciaData).subscribe({
        next: (id) => {
          this.successMessage.set('Incidencia creada exitosamente!');
          this.form.reset({
            nombre: '',
            descripcion: '',
            duracionMinutos: 30,
            fechaHoraInicio: this.getDefaultDateTime(),
            atraccionId: ''
          });

          setTimeout(() => {
            this.successMessage.set(null);
            this.showForm.set(false);
            this.incidenciaCreada.emit();
          }, 2000);

          console.log('Incidencia creada con ID:', id);
        },
        error: (error: Error) => {
          this.errorMessage.set(error.message);
        }
      });
    } catch (ex) {
      console.error('Error al crear incidencia:', ex);
      this.errorMessage.set('Ocurrió un error inesperado al crear la incidencia');
    }
  }

  isInvalid(control: 'nombre' | 'descripcion' | 'duracionMinutos' | 'fechaHoraInicio' | 'atraccionId'): boolean {
    const c = this.form.controls[control];
    return c.invalid && (c.touched || c.dirty);
  }

  getErrorMessage(control: 'nombre' | 'descripcion' | 'duracionMinutos' | 'fechaHoraInicio' | 'atraccionId'): string {
    const c = this.form.controls[control];

    if (c.hasError('required')) {
      return 'Este campo es requerido';
    }

    if (control === 'nombre' && c.hasError('minlength')) {
      return 'El nombre debe tener al menos 3 caracteres';
    }

    if (control === 'descripcion' && c.hasError('minlength')) {
      return 'La descripción debe tener al menos 10 caracteres';
    }

    if (control === 'duracionMinutos') {
      if (c.hasError('min')) {
        return 'La duración debe ser mayor a 0 minutos';
      }
      if (c.hasError('max')) {
        return 'La duración no puede superar 1440 minutos (24 horas)';
      }
    }

    return 'Campo inválido';
  }

  private getDefaultDateTime(): string {
    const now = new Date();
    now.setMinutes(now.getMinutes() - now.getTimezoneOffset());
    return now.toISOString().slice(0, 16);
  }

  private resetMessages(): void {
    this.successMessage.set(null);
    this.errorMessage.set(null);
  }
}
