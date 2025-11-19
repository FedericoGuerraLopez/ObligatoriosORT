import {
  Component,
  EventEmitter,
  Input,
  Output,
  inject,
  signal,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { Recompensa } from '../../modelos/recompensa.models';
import { RoleService } from '../../../../shared/Rol/servicios/Rol.service';

@Component({
  selector: 'app-recompensa-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './recompensa-card.component.html',
  styleUrls: ['./recompensa-card.component.css'],
})
export class RecompensaCardComponent {
  @Input({ required: true }) recompensa!: Recompensa;
  @Output() canjear = new EventEmitter<Recompensa>();
  @Output() eliminar = new EventEmitter<Recompensa>();

  private roleService = inject(RoleService);

  esVisitante = signal<boolean>(false);

  ngOnInit(): void {
    this.verificarRolVisitante();
  }

  private verificarRolVisitante(): void {
    this.esVisitante.set(this.roleService.esVisitante());
  }
}
