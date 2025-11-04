import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { UsuarioService } from '../../../shared/usuario/servicios/usuario.servicio';
import { UsuarioRequest, NivelMembresia } from '../../../shared/usuario/models/usuario.models';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent {
  loading = signal(false);
  showPassword = signal(false);
  showConfirmPassword = signal(false);
  errorMessage = signal<string | null>(null);
  successMessage = signal<string | null>(null);
  form;

  constructor(
    private fb: FormBuilder,
    private usuarioService: UsuarioService,
    private router: Router
  ) {
    this.form = this.fb.nonNullable.group({
      fullName: ['', [Validators.required, Validators.minLength(3)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      confirmPassword: ['', [Validators.required]],
      birthDate: ['', [Validators.required]],
      membresia: ['Basica' as NivelMembresia, [Validators.required]],
      acceptTerms: [false, [Validators.requiredTrue]]
    }, {
      validators: this.passwordMatchValidator
    });
  }

  passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const password = control.get('password');
    const confirmPassword = control.get('confirmPassword');

    if (!password || !confirmPassword) {
      return null;
    }

    return password.value === confirmPassword.value ? null : { passwordMismatch: true };
  }

  togglePassword(): void {
    this.showPassword.set(!this.showPassword());
  }

  toggleConfirmPassword(): void {
    this.showConfirmPassword.set(!this.showConfirmPassword());
  }

  async onSubmit(): Promise<void> {
    if (this.form.invalid || this.loading()) return;
    
    this.loading.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    try {
      const formData = this.form.getRawValue();
      
      const nombreCompleto = formData.fullName.trim().split(' ');
      const nombre = nombreCompleto[0];
      const apellido = nombreCompleto.length > 1 ? nombreCompleto.slice(1).join(' ') : nombreCompleto[0];

      // Convertir fecha de nacimiento a formato ISO
      const fechaNacimiento = new Date(formData.birthDate).toISOString();

      const usuarioRequest: UsuarioRequest = {
        nombre: nombre,
        apellido: apellido,
        email: formData.email,
        contrasena: formData.password,
        roles: [
          {
            nombre: 'RolVisitante',
            fecha: fechaNacimiento,
            nivelMembresia: formData.membresia
          }
        ],
        ticketsIds: null
      };

      this.usuarioService.registrarVisitante(usuarioRequest).subscribe({
        next: (response) => {
          console.log('Usuario registrado exitosamente:', response);
          this.successMessage.set('¡Registro exitoso! Redirigiendo al login...');
          this.loading.set(false);
          
          setTimeout(() => {
            this.router.navigate(['/login']);
          }, 2000);
        },
        error: (error) => {
          console.error('Error en el registro:', error);
          this.errorMessage.set(error.message || 'Error al registrar usuario');
          this.loading.set(false);
        }
      });

    } catch (err) {
      console.error('Error inesperado:', err);
      this.errorMessage.set('Ocurrió un error inesperado');
      this.loading.set(false);
    }
  }

  get f() { return this.form.controls; }
  
  isInvalid(ctrlName: 'fullName' | 'email' | 'password' | 'confirmPassword' | 'birthDate' | 'membresia'): boolean {
    const c = this.form.controls[ctrlName];
    return c.invalid && (c.dirty || c.touched);
  }

  get passwordsDoNotMatch(): boolean {
    return this.form.hasError('passwordMismatch') && 
           (this.form.controls.confirmPassword.dirty || this.form.controls.confirmPassword.touched);
  }
}