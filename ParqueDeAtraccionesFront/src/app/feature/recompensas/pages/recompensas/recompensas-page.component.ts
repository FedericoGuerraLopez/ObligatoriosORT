import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { RecompensasService } from '../../services/recompensa.service';
import { Recompensa, CrearRecompensaRequest, CanjeRequest } from '../../models/recompensa.models';
import { RecompensaCardComponent } from '../../components/recompensa-card/recompensa-card.component';

@Component({
  selector: 'app-recompensas-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RecompensaCardComponent],
  templateUrl: './recompensas-page.component.html',
  styleUrls: ['./recompensas-page.component.css']
})
export class RecompensasPageComponent implements OnInit {
  recompensas: Recompensa[] = [];
  cargando = false;
  error: string | null = null;

  // solo declarar
  formCanje!: FormGroup;
  formCrear!: FormGroup;

  constructor(private fb: FormBuilder, private recompensasSrv: RecompensasService) {
    // ✅ inicializar aquí (ya existe this.fb)
    this.formCanje = this.fb.nonNullable.group({
      usuarioId: ['', [Validators.required, Validators.pattern(/^[0-9a-fA-F-]{36}$/)]],
    });

    this.formCrear = this.fb.nonNullable.group({
      nombre: ['', Validators.required],
      descripcion: ['', Validators.required],
      costoPuntos: [0, [Validators.required, Validators.min(1)]],
      cantidadDisponible: [1, [Validators.required, Validators.min(1)]],
      nivelMembresiaRequerido: ['Ninguno']
    });
  }

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.cargando = true;
    this.recompensasSrv.obtenerTodas().subscribe({
      next: lista => { this.recompensas = lista; this.cargando = false; },
      error: _ => { this.error = 'Error al cargar recompensas'; this.cargando = false; }
    });
  }

  canjear(r: Recompensa): void {
    if (this.formCanje.invalid) { alert('Ingresá un usuarioId válido.'); return; }
    const req: CanjeRequest = { usuarioId: this.formCanje.getRawValue().usuarioId };
    this.recompensasSrv.canjear(r.id, req).subscribe({
      next: id => { alert(`Canje creado: ${id}`); this.cargar(); },
      error: _ => alert('Error al canjear la recompensa')
    });
  }

  crear(): void {
    if (this.formCrear.invalid) { alert('Completá todos los campos'); return; }
    const raw = this.formCrear.getRawValue();
    const payload: CrearRecompensaRequest = {
      nombre: raw.nombre,
      descripcion: raw.descripcion,
      costoPuntos: Number(raw.costoPuntos),
      cantidadDisponible: Number(raw.cantidadDisponible),
      nivelMembresiaRequerido: raw.nivelMembresiaRequerido
    };
    this.recompensasSrv.crear(payload).subscribe({
      next: id => {
        alert(`Recompensa creada: ${id}`);
        this.formCrear.reset({
          nombre: '',
          descripcion: '',
          costoPuntos: 0,
          cantidadDisponible: 1,
          nivelMembresiaRequerido: 'Ninguno'
        });
        this.cargar();
      },
      error: _ => alert('Error al crear recompensa')
    });
  }
}
