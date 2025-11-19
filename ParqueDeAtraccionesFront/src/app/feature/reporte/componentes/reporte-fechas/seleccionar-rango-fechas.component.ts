import { Component, EventEmitter, Output, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  FormGroup,
  FormControl,
  Validators,
} from '@angular/forms';

export interface RangoFechas {
  desde: string;
  hasta: string;
}

type RangoForm = FormGroup<{
  desde: FormControl<string>;
  hasta: FormControl<string>;
}>;

@Component({
  selector: 'app-seleccionar-rango-fechas',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './seleccionar-rango-fechas.component.html',
  styleUrls: ['./seleccionar-rango-fechas.component.css'],
})
export class SeleccionarRangoFechasComponent {
  private fb = inject(FormBuilder);

  @Output() rangoSeleccionado = new EventEmitter<RangoFechas>();

  filtroForm: RangoForm = this.fb.nonNullable.group({
    desde: this.fb.nonNullable.control('', Validators.required),
    hasta: this.fb.nonNullable.control('', Validators.required),
  });

  errorFechas: string | null = null;
  isLoading = false;

  buscar(): void {
    this.errorFechas = null;

    if (this.filtroForm.invalid) {
      this.errorFechas = 'Debés seleccionar ambas fechas.';
      return;
    }

    const { desde, hasta } = this.filtroForm.getRawValue();

    const dDesde = new Date(desde);
    const dHasta = new Date(hasta);

    if (dHasta < dDesde) {
      this.errorFechas =
        'La fecha "hasta" no puede ser menor que la fecha "desde".';
      return;
    }

    this.rangoSeleccionado.emit({ desde, hasta });
  }

  setLoading(loading: boolean): void {
    this.isLoading = loading;
  }
}
