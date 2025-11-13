import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { NavbarComponent } from '../../home/navegador/Navbar.component';
import { UsuarioService } from '../../../shared/usuario/servicios/usuario.servicio';
import { UsuarioRequest, RolRequest } from '../../../shared/usuario/models/usuario.models';

@Component({
  selector: 'app-crear-usuario',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, NavbarComponent],
  templateUrl: './crearUsuario.component.html',
  styleUrl: './crearUsuario.component.css'
})
export class CrearUsuarioComponent {
  form: FormGroup;
  showPassword = signal<boolean>(false);
  loading = signal<boolean>(false);
  errorMessage = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  rolesSeleccionados = signal<{
    visitante: boolean;
    administrador: boolean;
    operador: boolean;
  }>({
    visitante: false,
    administrador: false,
    operador: false
  });

  private usuarioService = UsuarioService.inject();

  constructor(
    private fb: FormBuilder,
    private router: Router
  ) {
    this.form = this.fb.group({
      nombre: ['', [Validators.required]],
      apellido: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]],
      contrasena: ['', [Validators.required, Validators.minLength(6)]],
      fechaNacimiento: [''],
      nivelMembresia: ['']
    }, { validators: this.alMenosUnRolValidator.bind(this) });
  }

  togglePassword(): void {
    this.showPassword.update(value => !value);
  }

  toggleRol(rol: 'visitante' | 'administrador' | 'operador'): void {
    this.rolesSeleccionados.update(roles => ({
      ...roles,
      [rol]: !roles[rol]
    }));

    if (rol === 'visitante' && !this.rolesSeleccionados().visitante) {
      this.form.patchValue({
        fechaNacimiento: '',
        nivelMembresia: ''
      });
      this.form.get('fechaNacimiento')?.clearValidators();
      this.form.get('nivelMembresia')?.clearValidators();
    }

    if (rol === 'visitante' && this.rolesSeleccionados().visitante) {
      this.form.get('fechaNacimiento')?.setValidators([Validators.required]);
      this.form.get('nivelMembresia')?.setValidators([Validators.required]);
    }

    this.form.get('fechaNacimiento')?.updateValueAndValidity();
    this.form.get('nivelMembresia')?.updateValueAndValidity();
    this.form.updateValueAndValidity();
  }

  alMenosUnRolValidator(group: FormGroup): { alMenosUnRol: boolean } | null {
    const roles = this.rolesSeleccionados();
    const tieneAlMenosUnRol = roles.visitante || roles.administrador || roles.operador;
    return tieneAlMenosUnRol ? null : { alMenosUnRol: true };
  }

  isInvalid(controlName: string): boolean {
    const control = this.form.get(controlName);
    return !!(control && control.invalid && (control.dirty || control.touched));
  }

  onSubmit(): void {
    if (this.form.invalid) {
      Object.keys(this.form.controls).forEach(key => {
        this.form.get(key)?.markAsTouched();
      });
      return;
    }

    this.loading.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    const roles: RolRequest[] = [];

    if (this.rolesSeleccionados().visitante) {
      roles.push({
        nombre: 'RolVisitante',
        fecha: this.form.value.fechaNacimiento,
        nivelMembresia: this.form.value.nivelMembresia
      });
    }

    if (this.rolesSeleccionados().administrador) {
      roles.push({
        nombre: 'RolAdministrador',
        fecha: null,
        nivelMembresia: null
      });
    }

    if (this.rolesSeleccionados().operador) {
      roles.push({
        nombre: 'RolOperadorDeAtracciones',
        fecha: null,
        nivelMembresia: null
      });
    }

    const usuarioRequest: UsuarioRequest = {
      nombre: this.form.value.nombre,
      apellido: this.form.value.apellido,
      email: this.form.value.email,
      contrasena: this.form.value.contrasena,
      roles: roles,
      ticketsIds: null
    };

    console.log('Enviando solicitud de creación de usuario:', usuarioRequest);

    this.usuarioService.crearUsuario(usuarioRequest).subscribe({
      next: (response) => {
        console.log('Usuario creado exitosamente:', response);
        this.loading.set(false);
        this.successMessage.set('Usuario creado exitosamente');
        
        setTimeout(() => {
          this.router.navigate(['/usuarios']);
        }, 2000);
      },
      error: (err) => {
        console.error('Error al crear usuario:', err);
        this.loading.set(false);
        this.errorMessage.set(err.message || 'Error al crear el usuario. Por favor, intenta de nuevo.');
      }
    });
  }
}