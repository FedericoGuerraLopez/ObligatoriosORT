import { Routes } from '@angular/router';
import { LoginComponent } from './feature/auth/components/login/login.component';
import { RegisterComponent } from './feature/auth/components/register/Register.component';
import { HomeComponent } from './feature/home/Home.component';
import { PerfilComponent} from './feature/perfil/perfil.component';
import { AgregarAtraccionComponent } from './feature/agregarAtraccion/components/agregarAtraccion.component';
import { AgregarEventoComponent } from './feature/agregarEventoTematico/components/agregarEvento.component';
import { IncidenciaFormComponent } from './feature/incidencias/components/incidencia-form/incidencia-form.component';
import { UsuariosListComponent } from './feature/gestionDeUsuarios/components/usuarios-list/usuario-list.component';
import { CrearUsuarioComponent } from './feature/crearUsuario/components/crearUsuario.component';
import { authGuard } from './core/guards/auth.guard';
import { RecompensasPageComponent } from './feature/recompensas/pages/recompensas/recompensas-page.component';
import { EstrategiaComponent } from './feature/estrategia/components/estrategia.component';
import { CrearRecompensaPageComponent } from './feature/recompensas/pages/crear-recompensa/crear-recompensa-page.component';
import { CrearVisitaPageComponent } from './feature/visita/components/crear-visita.components';
import { ConfigurarFechaHoraPageComponent } from './feature/fecha-hora/pages/configurar-fecha-hora-page/configurar-fecha-hora-page.component';
import { ReporteUsoAtraccionesComponent } from './feature/reporte/components/reporte-uso-atracciones/reporte-uso-atracciones.component';
import { MiActividadComponent } from './feature/miActividad/components/miActividad.component';
import { RankingComponent } from './feature/rankingDiario/components/ranking.component';
import { Pagina404Component } from './feature/pagina404/pagina404.component';
import { VisitasActivasPageComponent } from './feature/visita/pages/visitas-activas-page.component';
import { PuntuacionHistorialListComponent } from './feature/puntuacion-historial/components/puntuacion-historial-list/puntuacion-historial-list.component';


export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'registro', component: RegisterComponent },

  { path: 'home', component: HomeComponent, canActivate: [authGuard] },
  { path: 'atracciones', component: HomeComponent, canActivate: [authGuard] },
  { path: 'usuarios', component: UsuariosListComponent, canActivate: [authGuard] },
  { path: 'crear-usuario', component: CrearUsuarioComponent, canActivate: [authGuard] },
  { path: 'modificar-usuario', component: CrearUsuarioComponent, canActivate: [authGuard] },
  { path: 'agregar-atraccion', component: AgregarAtraccionComponent, canActivate: [authGuard] },
  { path: 'agregar-evento', component: AgregarEventoComponent, canActivate: [authGuard] },
  { path: 'crear-incidencia', component: IncidenciaFormComponent, canActivate: [authGuard] },
  { path: 'reclamar-recompensa', component: HomeComponent, canActivate: [authGuard] },
  { path: 'historial', component: PuntuacionHistorialListComponent, canActivate: [authGuard] },
  { path: 'perfil', component: PerfilComponent, canActivate: [authGuard] },
  { path: 'estrategia', component: EstrategiaComponent, canActivate: [authGuard] },
  { path: 'mi-actividad', component: MiActividadComponent, canActivate: [authGuard] },
  { path: 'recompensas', component: RecompensasPageComponent, canActivate: [authGuard]},
  { path: 'ranking', component: RankingComponent, canActivate: [authGuard]},
  { path: 'recompensas/canjear', redirectTo: 'recompensas', pathMatch: 'full' },
  { path: 'recompensas/crear', component: CrearRecompensaPageComponent },
  { path: 'visitas/crear', component: CrearVisitaPageComponent },
  { path: 'fecha-hora', component: ConfigurarFechaHoraPageComponent },
  { path: 'recompensas/crear', component: CrearRecompensaPageComponent, canActivate: [authGuard] },
  {path: 'reporte-uso' , component : ReporteUsoAtraccionesComponent, canActivate: [authGuard]},
  { path: 'visitas/activas', component: VisitasActivasPageComponent, canActivate: [authGuard] },
  { path: '**', component: Pagina404Component }
  
];