import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  Validators,
  FormGroup,
  FormControl,
} from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';

import { NavbarComponent } from '../home/componentes/navegador/Navbar.component';
import { VisitaService } from '../../shared/visita/servicios/visita.service';
import {
  Usuario,
  Atraccion,
  CrearVisitaRequest,
} from '../../shared/visita/modelos/visita.models';
import { FechaHoraService } from '../fecha-hora/servicios/fechaHora.servicio';

type CrearVisitaForm = FormGroup<{
  usuarioId: FormControl<string>;
  atraccionId: FormControl<string>;
}>;

@Component({
  selector: 'app-crear-visita-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NavbarComponent],
  templateUrl: './crearVisita.component.html',
  styleUrls: ['./crearVisita.component.css'],
})
export class CrearVisitaPageComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(VisitaService);
  private fechaSvc = inject(FechaHoraService);

  usuarios: Usuario[] = [];
  atracciones: Atraccion[] = [];

  mensajeExito = '';
  mensajeError = '';
  fechaActual = '';

  form: CrearVisitaForm = this.fb.nonNullable.group({
    usuarioId: this.fb.nonNullable.control('', Validators.required),
    atraccionId: this.fb.nonNullable.control('', Validators.required),
  });

  ngOnInit(): void {
    this.cargarUsuarios();
    this.cargarAtracciones();

    this.fechaSvc.obtener().subscribe({
      next: (r) => (this.fechaActual = r.fechaHora),
    });
  }

  cargarUsuarios(): void {
    this.svc.obtenerUsuarios().subscribe({
      next: (u) => (this.usuarios = u),
    });
  }

  cargarAtracciones(): void {
    this.svc.obtenerAtracciones().subscribe({
      next: (a) => (this.atracciones = a),
    });
  }

  crear(): void {
    this.mensajeExito = '';
    this.mensajeError = '';

    if (!this.form.value.usuarioId) {
      this.mensajeError = 'Debe seleccionar un usuario.';
      return;
    }

    if (!this.form.value.atraccionId) {
      this.mensajeError = 'Debe seleccionar una atracción.';
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();

    const req: CrearVisitaRequest = {
      usuarioId: v.usuarioId,
      atraccionId: v.atraccionId,
    };

    this.svc.crear(req).subscribe({
      next: (id) => {
        this.mensajeExito = `Visita creada exitosamente con ID: ${id}`;
        this.form.reset();
      },
      error: (err: HttpErrorResponse) => {
        if (err.status === 403) {
          this.mensajeError =
            'No tenés permiso para crear una visita. Solo los usuarios con rol de Operador pueden realizar esta acción.';
        } else {
          let errorMessage =
            'No se pudo crear la visita. Verificá usuario, atracción, edad, tickets y rol del operador.';

          if (err.error) {
            if (typeof err.error === 'object' && err.error.message) {
              errorMessage = err.error.message;
            } 
            else if (typeof err.error === 'string') {
              try {
                const parsedError = JSON.parse(err.error);
                if (parsedError.message) {
                  errorMessage = parsedError.message;
                } else {
                  errorMessage = err.error;
                }
              } catch (e) {
                errorMessage = err.error;
              }
            }
          }

          this.mensajeError = errorMessage;
        }
      },
    });
  }
}
