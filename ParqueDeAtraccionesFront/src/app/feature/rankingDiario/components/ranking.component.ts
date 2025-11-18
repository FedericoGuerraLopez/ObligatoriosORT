import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RankingService } from '../services/ranking.service';
import { RankingUsuario } from '../models/ranking';
import { NavbarComponent } from '../../home/navegador/Navbar.component';
import { RoleService } from '../../../shared/Rol/Rol.service';

@Component({
  selector: 'app-ranking',
  standalone: true,
  imports: [CommonModule, NavbarComponent],
  templateUrl: './ranking.component.html',
  styleUrls: ['./ranking.component.css']
})
export class RankingComponent {
  private rankingService = inject(RankingService);
  private roleService = inject(RoleService);
  usuarios = signal<RankingUsuario[]>([]);
  fechaRanking = signal<Date | null>(null);
  isLoading = signal(false);
  error = signal<string | null>(null);
  rankingGenerado = signal(false);
  esAdministrador = signal<boolean>(false);

  ngOnInit(): void {
    this.verificarRolAdministrador();
  }

  private verificarRolAdministrador(): void {
    this.esAdministrador.set(this.roleService.esAdministrador());
  }

  generarRanking(): void {
    this.isLoading.set(true);
    this.error.set(null);
    this.rankingGenerado.set(false);

    this.rankingService.obtenerTop10DelDia().subscribe({
      next: (data) => {
        this.usuarios.set(data);
        this.fechaRanking.set(new Date());
        this.rankingGenerado.set(true);
        this.isLoading.set(false);
      },
      error: (err) => {
        console.error('Error al obtener ranking:', err);
        this.error.set('Error al cargar el ranking. Por favor, intenta nuevamente.');
        this.isLoading.set(false);
      }
    });
  }

  formatearFecha(fecha: Date): string {
    return new Intl.DateTimeFormat('es-ES', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    }).format(fecha);
  }

  obtenerMedalla(posicion: number): string {
    switch (posicion) {
      case 1:
        return '🥇';
      case 2:
        return '🥈';
      case 3:
        return '🥉';
      default:
        return '';
    }
  }

  obtenerColorPosicion(posicion: number): string {
    switch (posicion) {
      case 1:
        return 'medalla-oro';
      case 2:
        return 'medalla-plata';
      case 3:
        return 'medalla-bronce';
      default:
        return '';
    }
  }
}