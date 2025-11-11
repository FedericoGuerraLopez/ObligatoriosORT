import { Routes } from '@angular/router';
import { LoginComponent } from './feature/auth/components/login/login.component';
import { RegisterComponent } from './feature/auth/components/register/Register.component';
import { HomeComponent } from './feature/home/Home.component';
import { PerfilComponent} from './feature/perfil/perfil.component';
import { AgregarAtraccionComponent } from './feature/agregarAtraccion/components/agregarAtraccion.component';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'registro', component: RegisterComponent },

  { path: 'home', component: HomeComponent, canActivate: [authGuard] },
  { path: 'atracciones', component: HomeComponent, canActivate: [authGuard] },
  { path: 'agregar-atraccion', component: AgregarAtraccionComponent, canActivate: [authGuard] },
  { path: 'reclamar-recompensa', component: HomeComponent, canActivate: [authGuard] },
  { path: 'historial', component: HomeComponent, canActivate: [authGuard] },
  { path: 'perfil', component: PerfilComponent, canActivate: [authGuard] },
];