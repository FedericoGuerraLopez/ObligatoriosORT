import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators,
  AbstractControl,
  ValidationErrors,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { UsuarioService } from '../../../../shared/usuario/servicios/usuario.servicio';
import { UsuarioRequest } from '../../../../shared/usuario/models/usuario.models';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css'],
})
export class RegisterComponent {
  loading = signal(false);
  showPassword = signal(false);
  showConfirmPassword = signal(false);
  successMessage = signal<string | null>(null);
  errorMessage = signal<string | null>(null);
  form;

  constructor(
    private fb: FormBuilder,
    private usuarioService: UsuarioService,
    private router: Router,
  ) {
    this.form = this.fb.nonNullable.group(
      {
        nombre: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(10)]],
        apellido: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(15)]],
        email: ['', [Validators.required, Validators.email]],
        password: ['', [Validators.required, Validators.minLength(6)]],
        confirmPassword: ['', [Validators.required]],
        birthDate: [''],
        nivelMembresia: ['Estándar - Acceso estándar al parque', [Validators.required]],
      },
      {
        validators: this.passwordMatchValidator,
      },
    );
  }

  passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const password = control.get('password');
    const confirmPassword = control.get('confirmPassword');

    if (!password || !confirmPassword) {
      return null;
    }

    return password.value === confirmPassword.value
      ? null
      : { passwordMismatch: true };
  }

  togglePassword(): void {
    this.showPassword.set(!this.showPassword());
  }

  toggleConfirmPassword(): void {
    this.showConfirmPassword.set(!this.showConfirmPassword());
  }

  onSubmit(): void {
    this.successMessage.set(null);
    this.errorMessage.set(null);

    if (this.form.invalid || this.loading()) {
      return;
    }

    this.loading.set(true);

    const formData = this.form.getRawValue();

    const nombre = formData.nombre.trim();
    const apellido = formData.apellido.trim();

    const usuarioData: UsuarioRequest = {
      nombre: nombre,
      apellido: apellido,
      email: formData.email,
      contrasena: formData.password,
      roles: [
        {
          Nombre: 'RolVisitante',
          Fecha: formData.birthDate || null,
          NivelMembresia: 'Estándar',
        },
      ],
      ticketsIds: null,
    };

    this.usuarioService.registrarVisitante(usuarioData).subscribe({
      next: (response) => {
        this.loading.set(false);
        this.successMessage.set(
          '¡Registro exitoso! Redirigiendo al inicio de sesión...',
        );
        this.form.reset();

        setTimeout(() => {
          this.router.navigate(['/login']);
        }, 2000);
      },
      error: (error: Error) => {
        this.loading.set(false);
        this.errorMessage.set(error.message);
      },
    });
  }

  get f() {
    return this.form.controls;
  }

  isInvalid(
    ctrlName:
      | 'nombre'
      | 'apellido'
      | 'email'
      | 'password'
      | 'confirmPassword'
      | 'birthDate'
      | 'nivelMembresia',
  ): boolean {
    const c = this.form.controls[ctrlName];
    return c.invalid && (c.dirty || c.touched);
  }

  get passwordsDoNotMatch(): boolean {
    return (
      this.form.hasError('passwordMismatch') &&
      (this.form.controls.confirmPassword.dirty ||
        this.form.controls.confirmPassword.touched)
    );
  }
}