// src/app/feature/recompensas/pages/recompensas/recompensas-page.component.ts
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup, FormControl } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { RecompensasService } from '../../services/recompensa.service';
import { Recompensa, CanjeRequest } from '../../models/recompensa.models';
import { RecompensaCardComponent } from '../../components/recompensa-card/recompensa-card.component';
import { NavbarComponent } from '../../../home/navegador/Navbar.component';

type CanjeForm = FormGroup<{
  usuarioId: FormControl<string>;
}>;

@Component({
  selector: 'app-recompensas-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, RecompensaCardComponent,NavbarComponent],
  templateUrl: './recompensas-page.component.html',
  styleUrls: ['./recompensas-page.component.css']
})
export class RecompensasPageComponent implements OnInit {

  private readonly fb = inject(FormBuilder);
  private readonly svc = inject(RecompensasService);
  private readonly router = inject(Router);

  recompensas: Recompensa[] = [];
  cargando = false;
  error: string | null = null;

  formCanje: CanjeForm = this.fb.nonNullable.group({
    usuarioId: this.fb.nonNullable.control('', { validators: [Validators.required] })
  });

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.cargando = true;
    this.error = null;

    this.svc.obtenerTodas().subscribe({
      next: (data) => {
        this.recompensas = data;
        this.cargando = false;
      },
      error: () => {
        this.error = 'No se pudieron cargar las recompensas';
        this.cargando = false;
      }
    });
  }

  onCanjear(rec: Recompensa): void {
    if (this.formCanje.invalid) {
      this.formCanje.markAllAsTouched();
      return;
    }

    const req: CanjeRequest = { usuarioId: this.formCanje.controls.usuarioId.value };
    this.svc.canjear(rec.id, req).subscribe({
      next: (id) => {
        alert(`Canje creado: ${id}`);
        this.cargar();
      },
      error: () => alert('Error al canjear')
    });
  }
}
