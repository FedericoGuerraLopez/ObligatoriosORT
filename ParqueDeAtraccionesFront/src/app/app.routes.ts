import { Routes } from '@angular/router';
import { LoginComponent } from './feature/auth/components/login/login.component';
import { RegisterComponent } from './feature/auth/components/register/Register.component';
import { HomeComponent } from './feature/home/Home.component';
import { PerfilComponent} from './feature/perfil/perfil.component';
import { RecompensasPageComponent } from './feature/recompensas/pages/recompensas/recompensas-page.component';
import { CrearRecompensaPageComponent } from './feature/recompensas/pages/crear-recompensa/crear-recompensa-page.component';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'registro', component: RegisterComponent },
  { path: 'home', component: HomeComponent },
  { path: 'atracciones', component: HomeComponent },
  { path: 'reclamar-recompensa', component: HomeComponent },
  { path: 'historial', component: HomeComponent },
  { path: 'perfil', component: PerfilComponent },
  { path: 'recompensas', component: RecompensasPageComponent },
  { path: 'recompensas/canjear', redirectTo: 'recompensas', pathMatch: 'full' },
  { path: 'recompensas/crear', component: CrearRecompensaPageComponent },
];