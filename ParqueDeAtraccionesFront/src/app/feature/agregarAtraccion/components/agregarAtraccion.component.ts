import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AgregarAtraccionService } from '../services/agregarAtraccion.service';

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
  private agregarAtraccionService = inject(AgregarAtraccionService);

  isSubmitting = signal<boolean>(false);
  errorMessage = signal<string>('');
  successMessage = signal<string>('');
  atraccionForm!: FormGroup;

  ngOnInit(): void {
    this.initForm();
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

  onSubmit(): void {
    if (this.atraccionForm.invalid) {
      this.markFormGroupTouched(this.atraccionForm);
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    const atraccionData = {
      nombre: this.atraccionForm.value.nombre,
      tipo: this.atraccionForm.value.tipo,
      descripcion: this.atraccionForm.value.descripcion,
      capacidadMaxima: this.atraccionForm.value.capacidadMaxima,
      edadMinima: this.atraccionForm.value.edadMinima,
      aforoActual: 0,
      cantIncidencias: 0
    };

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