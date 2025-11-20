import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavbarComponent } from './componentes/navegador/Navbar.component';
import { AtraccionesListComponent } from './componentes/atracciones/atracciones-list/atracciones-list.component';
import { EventosListComponent } from './componentes/EventosEspeciales/eventos-list/eventos-list.component';
import { TicketComponent } from './componentes/ticket/ticket.components';
import { FechaHoraService } from '../fecha-hora/servicios/fechaHora.servicio';
import { FechaHoraResponse } from '../fecha-hora/modelos/fechaHora.modelo';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    CommonModule,
    NavbarComponent,
    AtraccionesListComponent,
    EventosListComponent,
    TicketComponent,
  ],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css'],
})
export class HomeComponent implements OnInit, OnDestroy {
  private fechaSvc = inject(FechaHoraService);
  horaActual: FechaHoraResponse | null = null;
  private intervalo?: ReturnType<typeof setInterval>;

  ngOnInit(): void {
    this.cargarFecha();
    this.intervalo = setInterval(() => {
      this.cargarFecha();
    }, 1000);
  }

  ngOnDestroy(): void {
    if (this.intervalo) {
      clearInterval(this.intervalo);
    }
  }

  private cargarFecha(): void {
    this.fechaSvc.obtener().subscribe({
      next: (res) => (this.horaActual = res),
    });
  }
}
