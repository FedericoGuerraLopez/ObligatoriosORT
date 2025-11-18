import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  Validators,
  FormGroup,
  FormControl,
  AbstractControl,
  ValidationErrors,
} from '@angular/forms';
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
  styleUrls: ['./configurar-fecha-hora-page.component.css'],
})
export class ConfigurarFechaHoraPageComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(FechaHoraService);
  private router = inject(Router);

  horaActual: FechaHoraResponse | null = null;
  mensajeExito = '';
  mensajeError = '';
  loading = signal(false);

  minFecha = '';
  private fechaSistema: Date = new Date();

  form: FechaHoraForm = this.fb.nonNullable.group({
    fecha: this.fb.nonNullable.control('', {
      validators: [Validators.required],
    }),
  });

  ngOnInit(): void {
    this.cargarHora();
  }

  private setMinFecha(): void {
    const now = this.fechaSistema;

    const year = now.getFullYear();
    const month = (now.getMonth() + 1).toString().padStart(2, '0');
    const day = now.getDate().toString().padStart(2, '0');
    const hours = now.getHours().toString().padStart(2, '0');
    const minutes = now.getMinutes().toString().padStart(2, '0');

    this.minFecha = `${year}-${month}-${day}T${hours}:${minutes}`;
  }

  private fechaFuturaValidator = (
    control: AbstractControl,
  ): ValidationErrors | null => {
    const value = control.value as string | null;
    if (!value) {
      return null;
    }

    const seleccionada = new Date(value);
    const ahora = new Date(this.fechaSistema.getTime() - 60000);

    return seleccionada >= ahora ? null : { fechaPasada: true };
  };

  cargarHora(): void {
    this.svc.obtener().subscribe({
      next: (res) => {
        this.horaActual = res;
        this.fechaSistema = new Date(res.fechaHora);
        this.setMinFecha();
        
        this.form.controls.fecha.addValidators(this.fechaFuturaValidator);
        this.form.controls.fecha.updateValueAndValidity();
      },
      error: () => {
        
        this.fechaSistema = new Date();
        this.setMinFecha();
        this.form.controls.fecha.addValidators(this.fechaFuturaValidator);
        this.form.controls.fecha.updateValueAndValidity();
      },
    });
  }

  configurar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);

    const value = this.form.getRawValue();

    this.svc.configurar({ fecha: value.fecha }).subscribe({
      next: () => {
        this.mensajeExito = 'Fecha/hora configurada correctamente';
        this.loading.set(false);
        setTimeout(() => {
          this.router.navigate(['/home']);
        }, 1000);
      },
      error: (err) => {
        this.loading.set(false);
        this.mensajeError =
          'Error al configurar la fecha/hora. Intentá nuevamente.';

        setTimeout(() => {
          this.mensajeError = '';
        }, 5000);
      },
    });
  }
}
