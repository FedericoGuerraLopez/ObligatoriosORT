import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavbarComponent } from './navegador/Navbar.component';
import { AtraccionesListComponent } from './atracciones/components/atracciones-list/atracciones-list.component';
import { EventosListComponent } from './EventosEspeciales/components/eventos-list/eventos-list.component';
import { TicketComponent } from './ticket/components/ticket.components'

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, NavbarComponent, AtraccionesListComponent, EventosListComponent, TicketComponent],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent {
}