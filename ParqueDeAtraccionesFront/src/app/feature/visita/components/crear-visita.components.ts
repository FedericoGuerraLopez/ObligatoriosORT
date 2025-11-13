import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup, FormControl } from '@angular/forms';

import { NavbarComponent } from '../../home/navegador/Navbar.component';
import { VisitaService } from '../services/visita.service';
import { Usuario, Atraccion, CrearVisitaRequest } from '../models/visita.models';

type CrearVisitaForm = FormGroup<{
  usuarioId: FormControl<string>;
  atraccionId: FormControl<string>;
  fecha: FormControl<string>;
}>;

@Component({
  selector: 'app-crear-visita-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NavbarComponent],
  templateUrl: './crear-visita-page.component.html'
})
export class CrearVisitaPageComponent implements OnInit {

  private fb = inject(FormBuilder);
  private svc = inject(VisitaService);

  usuarios: Usuario[] = [];
  atracciones: Atraccion[] = [];

  mensajeExito = '';

  form: CrearVisitaForm = this.fb.nonNullable.group({
    usuarioId: this.fb.nonNullable.control('', Validators.required),
    atraccionId: this.fb.nonNullable.control('', Validators.required),
    fecha: this.fb.nonNullable.control('', Validators.required)
  });

  ngOnInit(): void {
    this.cargarUsuarios();
    this.cargarAtracciones();
  }

  cargarUsuarios(): void {
    this.svc.obtenerUsuarios().subscribe({
      next: (u) => this.usuarios = u
    });
  }

  cargarAtracciones(): void {
    this.svc.obtenerAtracciones().subscribe({
      next: (a) => this.atracciones = a
    });
  }

  crear(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();

    const req: CrearVisitaRequest = {
      usuarioId: v.usuarioId,
      atraccionId: v.atraccionId,
      fecha: v.fecha
    };

    this.svc.crear(req).subscribe({
      next: (id) => {
        this.mensajeExito = `Visita creada exitosamente con ID: ${id}`;
        this.form.reset();
      },
      error: () => alert('Error al crear visita')
    });
  }
}
