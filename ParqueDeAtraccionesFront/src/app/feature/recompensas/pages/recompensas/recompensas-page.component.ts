import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup, FormControl } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { RecompensasService } from '../../services/recompensa.service';
import { Recompensa, CanjeRequest } from '../../models/recompensa.models';
import { RecompensaCardComponent } from '../../components/recompensa-card/recompensa-card.component';
import { NavbarComponent } from '../../../home/navegador/Navbar.component';

type CanjeForm = FormGroup<{ usuarioId: FormControl<string>; }>;

@Component({
  selector: 'app-recompensas-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, NavbarComponent, RecompensaCardComponent],
  templateUrl: './recompensas-page.component.html',
  styleUrls: ['./recompensas-page.component.css']
})
export class RecompensasPageComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(RecompensasService);

  recompensas: Recompensa[] = [];
  cargando = false;
  error: string | null = null;

  // Mantenemos el form por simplicidad interna, pero ocultamos el input en el HTML
  formCanje: CanjeForm = this.fb.nonNullable.group({
    usuarioId: this.fb.nonNullable.control('', { validators: [Validators.required] })
  });

  ngOnInit(): void {
    // Tomar usuarioId del storage al iniciar
    const id = this.getUsuarioIdFromStorage();
    this.formCanje.controls.usuarioId.setValue(id);

    this.cargar();
  }

  private getUsuarioIdFromStorage(): string {
    // Clave esperada: 'usuarioId' (según LoginResponse.usuarioId)
    // Si lo guardaron con otra clave, podés agregar alternativas acá:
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
      }
    });
  }

  onCanjear(rec: Recompensa): void {
    // Armamos el request usando el usuarioId del storage
    const usuarioId = this.formCanje.controls.usuarioId.value;
    if (!usuarioId) {
      alert('No se encontró el usuario logueado. Volvé a iniciar sesión.');
      return;
    }

    const req: CanjeRequest = { usuarioId };
    this.svc.canjear(rec.id, req).subscribe({
      next: (id) => {
        alert(`Canje creado: ${id}`);
        this.cargar();
      },
      error: () => alert('Error al canjear')
    });
  }
}
