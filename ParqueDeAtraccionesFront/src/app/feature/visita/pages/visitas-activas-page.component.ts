
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, FormControl, Validators } from '@angular/forms';

import { NavbarComponent } from '../../home/navegador/Navbar.component';
import { VisitaService } from '../services/visita.service';
import { Usuario, Visita } from '../models/visita.models';

type FiltroForm = FormGroup<{
  usuarioId: FormControl<string>;
}>;

@Component({
  selector: 'app-visitas-activas-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NavbarComponent],
  templateUrl: './visitas-activas-page.component.html',
  styleUrls: ['./visitas-activas-page.component.css']
})
export class VisitasActivasPageComponent implements OnInit {

  private fb = inject(FormBuilder);
  private svc = inject(VisitaService);

  filtroForm: FiltroForm = this.fb.nonNullable.group({
    usuarioId: this.fb.nonNullable.control('', Validators.required)
  });

  usuarios: Usuario[] = [];
  visitas: Visita[] = [];

  isLoading = false;
  error: string | null = null;
  mensajeExito: string | null = null;
  mensajeError: string | null = null;

  ngOnInit(): void {
    this.cargarUsuarios();
  }

  cargarUsuarios(): void {
    this.svc.obtenerUsuarios().subscribe({
      next: (list) => this.usuarios = list,
      error: () => {
        this.error = 'No se pudieron cargar los usuarios.';
      }
    });
  }

  buscarVisitas(): void {
    this.error = null;
    this.mensajeExito = null;
    this.mensajeError = null;
    this.visitas = [];

    if (this.filtroForm.invalid) {
      this.error = 'Debés seleccionar un usuario.';
      return;
    }

    const usuarioId = this.filtroForm.controls.usuarioId.value;
    this.isLoading = true;

    this.svc.obtenerVisitasPorUsuario(usuarioId).subscribe({
      next: (list) => {
        // Solo visitas que aún no salieron
        this.visitas = list.filter(v => !v.salio);
        this.isLoading = false;
      },
      error: () => {
        this.error = 'No se pudieron cargar las visitas de este usuario.';
        this.isLoading = false;
      }
    });
  }

  marcarSalida(visita: Visita): void {
    this.mensajeExito = null;
    this.mensajeError = null;

    this.svc.marcarSalida(visita.visitaId).subscribe({
      next: () => {
        this.mensajeExito = 'Salida registrada correctamente.';
        // Volvemos a cargar las visitas activas del usuario
        this.buscarVisitas();
      },
      error: () => {
        this.mensajeError = 'No se pudo marcar la salida de la visita.';
      }
    });
  }
}
