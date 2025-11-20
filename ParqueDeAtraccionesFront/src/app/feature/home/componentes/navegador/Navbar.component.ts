import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { RoleService } from '../../../../shared/Rol/servicios/Rol.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './Navbar.component.html',
  styleUrls: ['./Navbar.component.css'],
})
export class NavbarComponent {
  private roleService = inject(RoleService);

  menuOpen = false;
  esVisitante = signal<boolean>(false);
  esOperador = signal<boolean>(false);
  esAdministrador = signal<boolean>(false);

  ngOnInit(): void {
    this.verificarRolVisitante();
    this.verificarRolAdministrador();
    this.verificarRolOperador();
  }

  private verificarRolVisitante(): void {
    this.esVisitante.set(this.roleService.esVisitante());
  }

  private verificarRolOperador(): void {
    this.esOperador.set(this.roleService.esOperador());
  }

  private verificarRolAdministrador(): void {
    this.esAdministrador.set(this.roleService.esAdministrador());
  }

  toggleMenu(): void {
    this.menuOpen = !this.menuOpen;
  }

  closeMenu(): void {
    this.menuOpen = false;
  }
}
