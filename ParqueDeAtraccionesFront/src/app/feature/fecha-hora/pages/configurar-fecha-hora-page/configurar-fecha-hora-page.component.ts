import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup, FormControl } from '@angular/forms';
import { Router } from '@angular/router';

import { NavbarComponent } from '../../../home/navegador/Navbar.component';
import { FechaHoraService } from '../../services/fecha-hora.service';
import { FechaHoraResponse } from '../../models/fecha-hora.models';

type FechaHoraForm = FormGroup<{
  fecha: FormControl<string>;
}>;

@Component({
  selector: 'app-configurar-fecha-hora-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NavbarComponent],
  templateUrl: './configurar-fecha-hora-page.component.html',
  styleUrls: ['./configurar-fecha-hora-page.component.css']
})
export class ConfigurarFechaHoraPageComponent implements OnInit {

  private fb = inject(FormBuilder);
  private svc = inject(FechaHoraService);
  private router = inject(Router);
  

  horaActual: FechaHoraResponse | null = null;
  mensajeExito = '';
  mensajeError = '';
  loading = signal(false);

  form: FechaHoraForm = this.fb.nonNullable.group({
    fecha: this.fb.nonNullable.control('', Validators.required)
  });

  ngOnInit(): void {
    this.cargarHora();
  }

  cargarHora(): void {
    this.svc.obtener().subscribe({
      next: (res) => this.horaActual = res
    });
  }

  configurar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();

    this.svc.configurar({ fecha: value.fecha }).subscribe({
      next: () => {
        this.mensajeExito = 'Fecha/hora configurada correctamente';
        setTimeout(() => {
          this.router.navigate(['/home']);
        }, 1000);
      },
      error: (err) => {
        this.loading.set(false);
        this.mensajeError = 'Error al configurar la fecha/hora. Intentá nuevamente.';
        console.error('Error al configurar fecha/hora:', err);
        
        setTimeout(() => {
          this.mensajeError = '';
        }, 5000);
      }
    });
  }
}
