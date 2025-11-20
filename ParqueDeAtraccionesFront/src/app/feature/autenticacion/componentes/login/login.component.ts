import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../servicios/auth.service';
import { UsuarioLoginRequest } from '../../../../shared/usuario/models/usuario.models';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { environment } from '../../../../../enviroments/environment';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, FormsModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
})
export class LoginComponent {
  loading = signal(false);
  showPassword = signal(false);
  successMessage = signal<string | null>(null);
  errorMessage = signal<string | null>(null);
  modalAbierto = signal(false);
  nuevaFecha = '';
  form;
  private apiUrl = `${environment.apiUrl}`;

  constructor(
    private fb: FormBuilder,
    private loginService: AuthService,
    private router: Router,
  ) {
    this.form = this.fb.group({
      Correo: this.fb.control('', {
        validators: [Validators.required, Validators.email],
        nonNullable: true,
      }),
      Contrasena: this.fb.control('', {
        validators: [Validators.required, Validators.minLength(6)],
        nonNullable: true,
      }),
    });
  }

  async onSubmit(): Promise<void> {
    this.successMessage.set(null);
    this.errorMessage.set(null);

    if (this.form.invalid || this.loading()) return;
    this.loading.set(true);

    try {
      const formData = this.form.getRawValue();
      const usuarioData: UsuarioLoginRequest = {
        Correo: formData.Correo,
        Contrasena: formData.Contrasena,
      };

      this.loginService.login(usuarioData).subscribe({
        next: (response) => {
          this.loading.set(false);
          localStorage.setItem('sessionString', response.sessionString);
          localStorage.setItem('usuarioId', response.usuarioId);
          localStorage.setItem('userRoles', JSON.stringify(response.roles));
          this.successMessage.set('¡Login exitoso! Redirigiendo a Home...');
          this.form.reset();

          setTimeout(() => {
            this.router.navigate(['/home']);
          }, 2000);
        },
        error: (error: Error) => {
          this.loading.set(false);
          this.errorMessage.set(error.message);
        },
      });
    } catch {}
  }

  togglePassword(): void {
    this.showPassword.set(!this.showPassword());
  }

  isInvalid(control: 'Correo' | 'Contrasena'): boolean {
    const c = this.form.controls[control];
    return c.invalid && (c.touched || c.dirty);
  }

  abrirConfig(): void {
    this.modalAbierto.set(true);
  }

  cerrarConfig(): void {
    this.modalAbierto.set(false);
  }

  guardarFecha(): void {
    if (!this.nuevaFecha) return;

    fetch(`${this.apiUrl}/FechaHoras`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ fecha: this.nuevaFecha }),
    })
      .then(() => {
        alert('Fecha configurada correctamente');
        this.cerrarConfig();
      })
      .catch(() => alert('Error configurando fecha'));
  }
}
