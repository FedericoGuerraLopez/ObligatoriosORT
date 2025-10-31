import { Routes } from '@angular/router';
import { LoginComponent } from './feature/auth/components/login/login.component';
import { RegisterComponent } from './feature/auth/components/register/Register.component';
import { HomeComponent } from './feature/home/Home.component';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'registro', component: RegisterComponent },
  { path: 'home', component: HomeComponent },
  { path: 'atracciones', component: HomeComponent }, // TODO: Crear AtraccionesComponent
  { path: 'reclamar-recompensa', component: HomeComponent }, // TODO: Crear RecompensaComponent
  { path: 'historial', component: HomeComponent }, // TODO: Crear HistorialComponent
  { path: 'perfil', component: HomeComponent }, // TODO: Crear PerfilComponent
];