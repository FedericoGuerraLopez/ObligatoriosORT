import { Component, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule, ActivatedRoute } from '@angular/router';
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
export class CrearUsuarioComponent implements OnInit {
  form: FormGroup;
  showPassword = signal<boolean>(false);
  loading = signal<boolean>(false);
  errorMessage = signal<string | null>(null);
  successMessage = signal<string | null>(null);
  modoEdicion = signal<boolean>(false);
  usuarioId = signal<string | null>(null);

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
    private router: Router,
    private route: ActivatedRoute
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

  ngOnInit(): void {
    // Verificar si estamos en modo edición basándonos en la ruta
    if (this.router.url.includes('/modificar-usuario')) {
      this.modoEdicion.set(true);
      this.cargarDatosUsuario();
    }
  }

  private cargarDatosUsuario(): void {
    const usuarioId = localStorage.getItem('usuarioId');

    if (!usuarioId) {
      console.error('No se encontró el ID del usuario en localStorage');
      this.errorMessage.set('No se pudo cargar la información del usuario');
      this.router.navigate(['/perfil']);
      return;
    }

    this.usuarioService.obtenerUsuarioPorId(usuarioId).subscribe({
      next: (usuario) => {
        console.log('Datos del usuario obtenidos para edición:', usuario);

        // Guardar el usuarioId para usarlo en la actualización
        this.usuarioId.set(usuarioId);

        // Pre-cargar datos del formulario
        this.form.patchValue({
          nombre: usuario.nombre,
          apellido: usuario.apellido,
          email: usuario.email,
          contrasena: ''
        });

        // Deshabilitar campo email en modo edición
        this.form.get('email')?.disable();

        // Hacer contraseña opcional en modo edición
        this.form.get('contrasena')?.clearValidators();
        this.form.get('contrasena')?.setValidators([Validators.minLength(6)]);
        this.form.get('contrasena')?.updateValueAndValidity();

        // Pre-seleccionar roles
        if (usuario.roles && usuario.roles.length > 0) {
          const rolesActuales = {
            visitante: usuario.roles.some(r => r.toLowerCase() === 'visitante'),
            administrador: usuario.roles.some(r => r.toLowerCase() === 'administrador'),
            operador: usuario.roles.some(r => r.toLowerCase() === 'operador')
          };

          this.rolesSeleccionados.set(rolesActuales);

          // Si es visitante, cargar datos específicos y deshabilitar membresía
          if (rolesActuales.visitante) {
            if (usuario.fechaNacimiento) {
              const fecha = new Date(usuario.fechaNacimiento);
              const fechaStr = fecha.toISOString().split('T')[0];
              this.form.patchValue({
                fechaNacimiento: fechaStr
              });
              this.form.get('fechaNacimiento')?.setValidators([Validators.required]);
            }

            if (usuario.membership) {
              this.form.patchValue({
                nivelMembresia: usuario.membership
              });
              // Deshabilitar membresía en modo edición
              this.form.get('nivelMembresia')?.disable();
            }
          }
        }
      },
      error: (err) => {
        console.error('Error al cargar datos del usuario:', err);
        this.errorMessage.set('Error al cargar los datos del usuario');
        this.router.navigate(['/perfil']);
      }
    });
  }

  togglePassword(): void {
    this.showPassword.update(value => !value);
  }

  toggleRol(rol: 'visitante' | 'administrador' | 'operador'): void {
    // En modo edición, solo permitir cambiar fecha de visitante
    if (this.modoEdicion()) {
      if (rol !== 'visitante') {
        return; // No permitir cambiar otros roles en modo edición
      }
      return; // No permitir deseleccionar visitante si ya está seleccionado
    }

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
    const formData = this.form.getRawValue(); // Obtener valores incluyendo campos deshabilitados

    if (this.rolesSeleccionados().visitante) {
      roles.push({
        Nombre: 'RolVisitante',
        Fecha: formData.fechaNacimiento,
        NivelMembresia: formData.nivelMembresia
      });
    }

    if (this.rolesSeleccionados().administrador) {
      roles.push({
        Nombre: 'RolAdministrador',
        Fecha: null,
        NivelMembresia: null
      });
    }

    if (this.rolesSeleccionados().operador) {
      roles.push({
        Nombre: 'RolOperadorDeAtracciones',
        Fecha: null,
        NivelMembresia: null
      });
    }

    // En modo edición, si la contraseña está vacía, enviar valor dummy
    const contrasenaFinal = this.modoEdicion() && (!formData.contrasena || formData.contrasena.trim() === '')
      ? '******'
      : formData.contrasena;

    const usuarioRequest: UsuarioRequest = {
      nombre: formData.nombre,
      apellido: formData.apellido,
      email: formData.email,
      contrasena: contrasenaFinal,
      roles: roles,
      ticketsIds: null
    };

    if (this.modoEdicion()) {
      // Modo edición - actualizar usuario
      console.log('Actualizando usuario:', usuarioRequest);

      this.usuarioService.actualizarUsuario(this.usuarioId()!, usuarioRequest).subscribe({
        next: (response) => {
          console.log('Usuario actualizado exitosamente:', response);
          this.loading.set(false);
          this.successMessage.set('Usuario actualizado exitosamente');

          setTimeout(() => {
            this.router.navigate(['/perfil']);
          }, 2000);
        },
        error: (err) => {
          console.error('Error al actualizar usuario:', err);
          this.loading.set(false);
          this.errorMessage.set(err.message || 'Error al actualizar el usuario. Por favor, intenta de nuevo.');
        }
      });
    } else {
      // Modo creación - crear usuario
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
}
