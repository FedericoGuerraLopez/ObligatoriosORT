import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  Validators,
  FormGroup,
  FormControl,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CrearRecompensaRequest, NivelMembresia } from '../recompensas/modelos/recompensa.models';
import { RecompensasService } from '../recompensas/servicios/recompensa.service';
import { NavbarComponent } from '../home/componentes/navegador/Navbar.component';

type CrearForm = FormGroup<{
  nombre: FormControl<string>;
  descripcion: FormControl<string>;
  costoPuntos: FormControl<number>;
  cantidadDisponible: FormControl<number>;
  nivelMembresiaRequerido: FormControl<NivelMembresia | 'Ninguno'>;
}>;

@Component({
  selector: 'app-crear-recompensa-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, NavbarComponent],
  templateUrl: './crear-recompensa-page.component.html',
  styleUrls: ['./crear-recompensa-page.component.css'],
})
export class CrearRecompensaPageComponent {
  private readonly fb = inject(FormBuilder);
  private readonly svc = inject(RecompensasService);
  private readonly router = inject(Router);

  niveles: ReadonlyArray<NivelMembresia | 'Ninguno'> = [
    'Ninguno',
    'Estándar',
    'Premium',
    'VIP',
  ];
  mensajeExito = '';
  mensajeError = '';
  loading = signal(false);

  form: CrearForm = this.fb.nonNullable.group({
    nombre: this.fb.nonNullable.control('', [
      Validators.required,
      Validators.maxLength(80),
    ]),
    descripcion: this.fb.nonNullable.control('', [
      Validators.required,
      Validators.maxLength(500),
    ]),
    costoPuntos: this.fb.nonNullable.control(0, [
      Validators.required,
      Validators.min(0),
    ]),
    cantidadDisponible: this.fb.nonNullable.control(1, [
      Validators.required,
      Validators.min(1),
    ]),
    nivelMembresiaRequerido: this.fb.nonNullable.control<
      'Ninguno' | NivelMembresia
    >('Ninguno', [Validators.required]),
  });

  crear(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.mensajeError = 'Por favor, completá todos los campos correctamente.';
      setTimeout(() => {
        this.mensajeError = '';
      }, 3000);
      return;
    }

    this.loading.set(true);
    this.mensajeExito = '';
    this.mensajeError = '';

    const v = this.form.getRawValue();

    const req: CrearRecompensaRequest = {
      nombre: v.nombre,
      descripcion: v.descripcion,
      costoPuntos: v.costoPuntos,
      cantidadDisponible: v.cantidadDisponible,
      nivelMembresiaRequerido:
        v.nivelMembresiaRequerido === 'Ninguno'
          ? null
          : v.nivelMembresiaRequerido,
    };

    this.svc.crear(req).subscribe({
      next: () => {
        this.loading.set(false);
        this.mensajeExito = '✅ Recompensa creada con éxito';
        this.form.reset({
          nombre: '',
          descripcion: '',
          costoPuntos: 0,
          cantidadDisponible: 1,
          nivelMembresiaRequerido: 'Ninguno',
        });

        setTimeout(() => {
          this.router.navigate(['/recompensas']);
        }, 1500);
      },
      error: (err) => {
        this.loading.set(false);
        this.mensajeError = 'Error al crear la recompensa. Intentá nuevamente.';
        setTimeout(() => {
          this.mensajeError = '';
        }, 5000);
      },
    });
  }

  isInvalid(controlName: keyof CrearForm['controls']): boolean {
    const control = this.form.controls[controlName];
    return control.invalid && (control.dirty || control.touched);
  }
}
