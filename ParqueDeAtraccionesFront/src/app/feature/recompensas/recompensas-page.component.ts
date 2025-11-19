import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  Validators,
  FormGroup,
  FormControl,
} from '@angular/forms';
import { RouterLink } from '@angular/router';
import { RecompensasService } from './servicios/recompensa.service';
import { CanjeRequest, Recompensa } from './modelos/recompensa.models';
import { RecompensaCardComponent } from './componentes/recompensa-card/recompensa-card.component';
import { NavbarComponent } from '../home/componentes/navegador/Navbar.component';
import { RoleService } from '../../shared/Rol/servicios/Rol.service';

type CanjeForm = FormGroup<{ usuarioId: FormControl<string> }>;

@Component({
  selector: 'app-recompensas-page',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    NavbarComponent,
    RecompensaCardComponent,
  ],
  templateUrl: './recompensas-page.component.html',
  styleUrls: ['./recompensas-page.component.css'],
})
export class RecompensasPageComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(RecompensasService);
  private roleService = inject(RoleService);

  recompensas: Recompensa[] = [];
  cargando = false;
  error: string | null = null;
  mensajeExito: string | null = null;
  mensajeError: string | null = null;
  esOperador = signal<boolean>(false);
  esAdmin = signal<boolean>(false);
  esOperadorOAdmin = computed(() => this.esAdmin() || this.esOperador());

  formCanje: CanjeForm = this.fb.nonNullable.group({
    usuarioId: this.fb.nonNullable.control('', {
      validators: [Validators.required],
    }),
  });

  ngOnInit(): void {
    this.verificarRolOperador();
    this.verificarRolAdministrador();
    const id = this.getUsuarioIdFromStorage();
    this.formCanje.controls.usuarioId.setValue(id);
    this.cargar();
  }

  private verificarRolOperador(): void {
    this.esOperador.set(this.roleService.esOperador());
  }

  private verificarRolAdministrador(): void {
    this.esAdmin.set(this.roleService.esAdministrador());
  }

  private getUsuarioIdFromStorage(): string {
    return (
      localStorage.getItem('usuarioId') ||
      sessionStorage.getItem('usuarioId') ||
      ''
    );
  }

  cargar(): void {
    this.cargando = true;
    this.error = null;

    this.svc.obtenerTodas().subscribe({
      next: (recs) => {
        this.recompensas = recs;
        this.cargando = false;
      },
      error: () => {
        this.error = 'No se pudieron cargar las recompensas';
        this.cargando = false;
      },
    });
  }

  onCanjear(rec: Recompensa): void {
    this.mensajeExito = null;
    this.mensajeError = null;

    const usuarioId = this.formCanje.controls.usuarioId.value;
    if (!usuarioId) {
      this.mensajeError =
        'No se encontró el usuario logueado. Volvé a iniciar sesión.';
      return;
    }

    const req: CanjeRequest = { usuarioId };
    this.svc.canjear(rec.id, req).subscribe({
      next: (id) => {
        this.mensajeExito = `¡Canje realizado correctamente! ${rec.nombre} canjeada.`;
        setTimeout(() => {
          this.mensajeExito = null;
        }, 3000);
        this.cargar();
      },
      error: (err) => {
        const msg =
          typeof err.error === 'string' && err.error
            ? err.error
            : 'No se pudo realizar el canje. Verificá que tengas puntos suficientes y que la recompensa esté disponible.';
        this.mensajeError = msg;
        setTimeout(() => {
          this.mensajeError = null;
        }, 5000);
      },
    });
  }

  onEliminar(rec: Recompensa): void {
    if (
      !confirm(
        `¿Estás seguro de que querés eliminar la recompensa "${rec.nombre}"?`,
      )
    ) {
      return;
    }

    this.svc.eliminar(rec.id).subscribe({
      next: () => {
        this.mensajeExito = `Recompensa "${rec.nombre}" eliminada correctamente.`;
        setTimeout(() => {
          this.mensajeExito = null;
        }, 3000);
        this.cargar();
      },
      error: (err) => {
        this.mensajeError =
          'No se pudo eliminar la recompensa. Intentá nuevamente.';
        setTimeout(() => {
          this.mensajeError = null;
        }, 5000);
      },
    });
  }
}
