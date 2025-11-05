import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { UsuarioService } from '../../../../shared/usuario/servicios/usuario.servicio';
import { UsuarioRequest } from '../../../../shared/usuario/models/usuario.models';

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
  successMessage = signal<string | null>(null);
  errorMessage = signal<string | null>(null);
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
      birthDate: [''],
      nivelMembresia: ['Basica', [Validators.required]], // Nuevo campo con valor por defecto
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

  onSubmit(): void {
    this.successMessage.set(null);
    this.errorMessage.set(null);

    if (this.form.invalid || this.loading()) {
      return;
    }

    this.loading.set(true);

    const formData = this.form.getRawValue();
    
    const nameParts = formData.fullName.trim().split(' ');
    const nombre = nameParts[0];
    const apellido = nameParts.slice(1).join(' ') || nombre;

    const usuarioData: UsuarioRequest = {
      nombre: nombre,
      apellido: apellido,
      email: formData.email,
      contrasena: formData.password,
      roles: [
        {
          nombre: 'RolVisitante',
          fecha: formData.birthDate || null,
          nivelMembresia: formData.nivelMembresia
        }
      ],
      ticketsIds: null
    };

    this.usuarioService.registrarVisitante(usuarioData).subscribe({
      next: (response) => {
        this.loading.set(false);
        this.successMessage.set('¡Registro exitoso! Redirigiendo al inicio de sesión...');
        this.form.reset();
        
        setTimeout(() => {
          this.router.navigate(['/login']);
        }, 2000);
        
        console.log('Usuario registrado con ID:', response.id);
      },
      error: (error: Error) => {
        this.loading.set(false);
        this.errorMessage.set(error.message);
        console.error('Error en el registro:', error);
      }
    });
  }

  get f() { 
    return this.form.controls; 
  }
  
  isInvalid(ctrlName: 'fullName' | 'email' | 'password' | 'confirmPassword' | 'birthDate' | 'nivelMembresia'): boolean {
    const c = this.form.controls[ctrlName];
    return c.invalid && (c.dirty || c.touched);
  }

  get passwordsDoNotMatch(): boolean {
    return this.form.hasError('passwordMismatch') && 
           (this.form.controls.confirmPassword.dirty || this.form.controls.confirmPassword.touched);
  }
}