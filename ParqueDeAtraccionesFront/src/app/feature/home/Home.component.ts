import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavbarComponent } from './navegador/Navbar.component';
import { AtraccionesListComponent } from './atracciones/components/atracciones-list/atracciones-list.component';
import { EventosListComponent } from './EventosEspeciales/components/eventos-list/eventos-list.component';
import { TicketComponent } from './ticket/components/ticket.components';
import { FechaHoraService } from '../fecha-hora/services/fecha-hora.service';
import { FechaHoraResponse } from '../fecha-hora/models/fecha-hora.models';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    CommonModule,
    NavbarComponent,
    AtraccionesListComponent,
    EventosListComponent,
    TicketComponent
  ],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {

  private fechaSvc = inject(FechaHoraService);
  horaActual: FechaHoraResponse | null = null;

  ngOnInit(): void {
    this.fechaSvc.obtener().subscribe({
      next: res => this.horaActual = res
    });
  }
}
