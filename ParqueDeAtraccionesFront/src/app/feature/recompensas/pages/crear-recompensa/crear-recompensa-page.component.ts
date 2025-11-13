import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup, FormControl } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CrearRecompensaRequest, NivelMembresia } from '../../models/recompensa.models';
import { RecompensasService } from '../../services/recompensa.service';
import { NavbarComponent } from '../../../home/navegador/Navbar.component';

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
  templateUrl: './crear-recompensa-page.component.html'
})
export class CrearRecompensaPageComponent {

  private readonly fb = inject(FormBuilder);
  private readonly svc = inject(RecompensasService);
  private readonly router = inject(Router);

  niveles: ReadonlyArray<NivelMembresia | 'Ninguno'> = ['Ninguno', 'Estandar', 'Premium', 'VIP'];
  mensajeExito = '';

  form: CrearForm = this.fb.nonNullable.group({
    nombre: this.fb.nonNullable.control('', [Validators.required, Validators.maxLength(80)]),
    descripcion: this.fb.nonNullable.control('', [Validators.required, Validators.maxLength(500)]),
    costoPuntos: this.fb.nonNullable.control(0, [Validators.required, Validators.min(0)]),
    cantidadDisponible: this.fb.nonNullable.control(1, [Validators.required, Validators.min(1)]),
    nivelMembresiaRequerido: this.fb.nonNullable.control<'Ninguno' | NivelMembresia>('Ninguno', [Validators.required])
  });

  crear(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();

    const req: CrearRecompensaRequest = {
      nombre: v.nombre,
      descripcion: v.descripcion,
      costoPuntos: v.costoPuntos,
      cantidadDisponible: v.cantidadDisponible,
      nivelMembresiaRequerido: v.nivelMembresiaRequerido === 'Ninguno' ? null : v.nivelMembresiaRequerido
    };

    this.svc.crear(req).subscribe({
      next: () => {
        this.mensajeExito = '✅ Recompensa creada con éxito';
        this.form.reset({
          nombre: '',
          descripcion: '',
          costoPuntos: 0,
          cantidadDisponible: 1,
          nivelMembresiaRequerido: 'Ninguno'
        });
        setTimeout(() => {
          this.mensajeExito = '';
        }, 1000);
      },
      error: () => alert('Error al crear recompensa')
    });
  }
}
