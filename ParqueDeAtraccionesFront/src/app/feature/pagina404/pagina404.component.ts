import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-pagina404',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './pagina404.component.html',
  styleUrls: ['./pagina404.component.css'],
})
export class Pagina404Component {
  constructor(private router: Router) {}

  irAtras(): void {
    window.history.back();
  }
}
