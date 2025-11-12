
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Recompensa } from '../../models/recompensa.models';
import { NavbarComponent } from '../../../home/navegador/Navbar.component';

@Component({
  selector: 'app-recompensa-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './recompensa-card.component.html',
  styleUrls: ['./recompensa-card.component.css']
})
export class RecompensaCardComponent {
  @Input({ required: true }) recompensa!: Recompensa;
  @Output() canjear = new EventEmitter<Recompensa>();
}
