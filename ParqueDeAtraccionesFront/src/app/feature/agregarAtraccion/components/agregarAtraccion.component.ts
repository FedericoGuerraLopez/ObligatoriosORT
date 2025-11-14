import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { AgregarAtraccionService } from '../services/agregarAtraccion.service';
import { AtraccionService } from '../../home/atracciones/services/atraccion.service';

@Component({
  selector: 'app-agregar-atraccion',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './agregarAtraccion.component.html',
  styleUrls: ['./agregarAtraccion.component.css']
})
export class AgregarAtraccionComponent implements OnInit {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private agregarAtraccionService = inject(AgregarAtraccionService);
  private atraccionService = inject(AtraccionService);

  isSubmitting = signal<boolean>(false);
  errorMessage = signal<string>('');
  successMessage = signal<string>('');
  atraccionForm!: FormGroup;

  modoEdicion = signal<boolean>(false);
  atraccionId = signal<string | null>(null);

  ngOnInit(): void {
    this.initForm();
    this.checkModoEdicion();
  }

  private initForm(): void {
    this.atraccionForm = this.fb.group({
      nombre: ['', [Validators.required, Validators.minLength(3)]],
      tipo: ['', Validators.required],
      descripcion: ['', [Validators.required, Validators.minLength(10)]],
      capacidadMaxima: [1, [Validators.required, Validators.min(1)]],
      edadMinima: [1, [Validators.required, Validators.min(1), Validators.max(100)]]
    });
  }

  private checkModoEdicion(): void {
    this.route.queryParams.subscribe(params => {
      if (params['id']) {
        this.modoEdicion.set(true);
        this.atraccionId.set(params['id']);
        this.cargarDatosAtraccion(params['id']);
      }
    });
  }

  private cargarDatosAtraccion(id: string): void {
    this.atraccionService.obtenerAtraccionPorId(id).subscribe({
      next: (atraccion) => {
        this.atraccionForm.patchValue({
          nombre: atraccion.nombre,
          tipo: atraccion.tipo,
          descripcion: atraccion.descripcion,
          capacidadMaxima: atraccion.capacidadMaxima,
          edadMinima: atraccion.edadMinima
        });
        // Deshabilitar el campo nombre en modo edición
        this.atraccionForm.get('nombre')?.disable();
      },
      error: (error) => {
        console.error('Error al cargar atracción:', error);
        this.errorMessage.set('Error al cargar los datos de la atracción');
        this.router.navigate(['/home']);
      }
    });
  }

  onSubmit(): void {
    if (this.atraccionForm.invalid) {
      this.markFormGroupTouched(this.atraccionForm);
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    const atraccionData = {
      nombre: this.atraccionForm.get('nombre')?.value,
      tipo: this.atraccionForm.value.tipo,
      descripcion: this.atraccionForm.value.descripcion,
      capacidadMaxima: this.atraccionForm.value.capacidadMaxima,
      edadMinima: this.atraccionForm.value.edadMinima,
      aforoActual: 0,
      cantIncidencias: 0
    };

    if (this.modoEdicion() && this.atraccionId()) {
      // Modo edición - actualizar
      console.log('Actualizando atracción:', atraccionData);
      this.atraccionService.actualizarAtraccion(this.atraccionId()!, atraccionData).subscribe({
        next: (response) => {
          console.log('Atracción actualizada exitosamente:', response);
          this.successMessage.set('¡Atracción actualizada exitosamente!');
          this.isSubmitting.set(false);

          setTimeout(() => {
            this.router.navigate(['/home']);
          }, 1000);
        },
        error: (error) => {
          console.error('Error al actualizar atracción:', error);
          this.errorMessage.set(
            error.error?.message ||
            'Ocurrió un error al actualizar la atracción. Por favor, intente nuevamente.'
          );
          this.isSubmitting.set(false);
        }
      });
    } else {
      // Modo creación - agregar nueva
      console.log('Enviando atracción:', atraccionData);
      this.agregarAtraccionService.agregarAtraccion(atraccionData).subscribe({
        next: (response) => {
          console.log('Atracción agregada exitosamente:', response);
          this.successMessage.set('¡Atracción agregada exitosamente!');
          this.isSubmitting.set(false);

          setTimeout(() => {
            this.router.navigate(['/home']);
          }, 2000);
        },
        error: (error) => {
          console.error('Error al agregar atracción:', error);
          this.errorMessage.set(
            error.error?.message ||
            'Ocurrió un error al agregar la atracción. Por favor, intente nuevamente.'
          );
          this.isSubmitting.set(false);
        }
      });
    }
  }


  cancelar(): void {
    this.router.navigate(['/home']);
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();

      if (control instanceof FormGroup) {
        this.markFormGroupTouched(control);
      }
    });
  }
}