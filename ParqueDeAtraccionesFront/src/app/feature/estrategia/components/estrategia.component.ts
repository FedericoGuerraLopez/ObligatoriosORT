import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NavbarComponent } from '../../../feature/home/navegador/Navbar.component';
import { EstrategiaService } from '../services/estrategia.servicio';
import { AtraccionService } from '../../../feature/home/atracciones/services/atraccion.service';
import { EstrategiaResponse, EstrategiaTipo, EstrategiaRequest, PluginInfo } from '../models/estrategia';
import { Atraccion } from '../../../shared/atraccion/models/atraccion.models';
import { RoleService } from '../../../shared/Rol/Rol.service';

@Component({
  selector: 'app-estrategia',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './estrategia.component.html',
  styleUrls: ['./estrategia.component.css']
})
export class EstrategiaComponent implements OnInit {
  private estrategiaService = inject(EstrategiaService);
  private atraccionService = inject(AtraccionService);
  private roleService = inject(RoleService);

  estrategiaActiva = signal<EstrategiaResponse | null>(null);
  mostrarModal = signal(false);
  tipoSeleccionado = signal('');
  atracciones = signal<Atraccion[]>([]);
  atraccionesSeleccionadas = signal<string[]>([]);
  puntosBonificacion = signal(120);
  ventanaMinutos = signal(15);
  cargando = signal(false);
  error = signal('');
  esAdministrador = signal<boolean>(false);
  

  pluginsDisponibles = signal<PluginInfo[]>([]);
  cargandoPlugins = signal(false);


  estrategiasBase: EstrategiaTipo[] = [
    {
      tipo: 'PorAtraccion',
      nombre: 'Por Atracción',
      descripcion: 'Otorga puntos fijos al visitar cada atracción',
      esPlugin: false
    },
    {
      tipo: 'PorCombo',
      nombre: 'Por Combo',
      descripcion: 'Otorga puntos extra al visitar un conjunto específico atracciones en un tiempo determinado',
      esPlugin: false
    },
    {
      tipo: 'PorEvento',
      nombre: 'Por Evento',
      descripcion: 'Otorga puntos extra al visitar atracciones que pertenecen a un evento temático',
      esPlugin: false
    }
  ];


  get estrategiasTipos(): EstrategiaTipo[] {
    const plugins = this.pluginsDisponibles();
    const estrategiasPlugins: EstrategiaTipo[] = plugins.map(plugin => ({
      tipo: plugin.typeFullName,
      nombre: plugin.nombre,
      descripcion: `Plugin personalizado: ${plugin.nombre}`,
      esPlugin: true,
      typeFullName: plugin.typeFullName
    }));

    return [...this.estrategiasBase, ...estrategiasPlugins];
  }

  ngOnInit(): void {
    this.verificarRolAdministrador();
    this.cargarEstrategiaActiva();
    this.cargarAtracciones();
    this.cargarPlugins(); 
  }

  private verificarRolAdministrador(): void {
    this.esAdministrador.set(this.roleService.esAdministrador());
  }

  cargarEstrategiaActiva(): void {
    this.cargando.set(true);
    this.error.set('');
    
    this.estrategiaService.obtenerEstrategiaActiva().subscribe({
      next: (estrategia) => {
        this.estrategiaActiva.set(estrategia);
        this.cargando.set(false);
      },
      error: (err) => {
        this.estrategiaActiva.set(null);
        this.cargando.set(false);
      }
    });
  }

  cargarAtracciones(): void {
    this.atraccionService.obtenerAtracciones().subscribe({
      next: (atracciones) => {
        this.atracciones.set(atracciones);
      },
      error: (err) => {
        console.error('Error al cargar atracciones:', err);
      }
    });
  }

  
  cargarPlugins(): void {
    this.cargandoPlugins.set(true);
    
    this.estrategiaService.obtenerPlugins().subscribe({
      next: (plugins) => {
        this.pluginsDisponibles.set(plugins);
        this.cargandoPlugins.set(false);
      },
      error: (err) => {
        console.error('Error al cargar plugins:', err);
        this.pluginsDisponibles.set([]);
        this.cargandoPlugins.set(false);
      }
    });
  }

  abrirModal(): void {
    this.mostrarModal.set(true);
    this.tipoSeleccionado.set('');
    this.atraccionesSeleccionadas.set([]);
    this.puntosBonificacion.set(120);
    this.ventanaMinutos.set(15);
    this.error.set('');
  }

  cerrarModal(): void {
    this.mostrarModal.set(false);
    this.tipoSeleccionado.set('');
    this.atraccionesSeleccionadas.set([]);
    this.error.set('');
  }

  toggleAtraccion(atraccionId: string): void {
    const seleccionadas = this.atraccionesSeleccionadas();
    if (seleccionadas.includes(atraccionId)) {
      this.atraccionesSeleccionadas.set(seleccionadas.filter(id => id !== atraccionId));
    } else {
      this.atraccionesSeleccionadas.set([...seleccionadas, atraccionId]);
    }
  }

  cambiarEstrategia(): void {
    const tipo = this.tipoSeleccionado();
    
    if (!tipo) {
      this.error.set('Debes seleccionar un tipo de estrategia');
      return;
    }

  
    if (tipo === 'PorCombo' && this.atraccionesSeleccionadas().length < 2) {
      this.error.set('Debes seleccionar al menos 2 atracciones para el combo');
      return;
    }

    this.cargando.set(true);
    this.error.set('');

  
    const estrategiaSeleccionada = this.estrategiasTipos.find(e => e.tipo === tipo);
    
    const request: EstrategiaRequest = {
      tipoEstrategia: estrategiaSeleccionada?.esPlugin ? '' : tipo
    };

  
    if (estrategiaSeleccionada?.esPlugin) {
      request.pluginTypeFullName = estrategiaSeleccionada.typeFullName;
    }


    if (tipo === 'PorCombo') {
      request.atraccionesIds = this.atraccionesSeleccionadas();
      request.puntosBonificacion = this.puntosBonificacion();
      request.ventanaMinutos = this.ventanaMinutos();
    }

    this.estrategiaService.cambiarEstrategiaActiva(request).subscribe({
      next: () => {
        this.cargando.set(false);
        this.cerrarModal();
        this.cargarEstrategiaActiva();
      },
      error: (err) => {
        let mensajeError = 'Error desconocido al cambiar la estrategia.';
        
        if (err.status === 403) {
          mensajeError = 'No tienes permisos de administrador para cambiar la estrategia.';
        } else if (err.status === 401) {
          mensajeError = 'Tu sesión ha expirado. Por favor, vuelve a iniciar sesión.';
        } else if (err.status === 400) {
          mensajeError = `Datos inválidos. ${err.error || err.message}`;
        } else if (err.status === 500) {
          mensajeError = `Error en el servidor. ${err.error || err.message}`;
        } else if (err.error && typeof err.error === 'string') {
          mensajeError = `Error ${err.status}: ${err.error}`;
        } else if (err.message) {
          mensajeError = `Error ${err.status}: ${err.message}`;
        }
        
        this.error.set(mensajeError);
        this.cargando.set(false);
      }
    });
  }

  getNombreEstrategia(nombre: string): string {

    const estrategiaBase = this.estrategiasBase.find(e => nombre.includes(e.tipo));
    if (estrategiaBase) {
      return estrategiaBase.nombre;
    }
    
 
    const plugin = this.pluginsDisponibles().find(p => nombre.includes(p.nombre));
    if (plugin) {
      return plugin.nombre;
    }
    
    return nombre;
  }

  getIconoEstrategia(tipo: string, esPlugin: boolean): string {
    if (esPlugin) {
      return 'bi-plugin';
    }
    
    switch(tipo) {
      case 'PorAtraccion': return 'bi-star-fill';
      case 'PorCombo': return 'bi-diagram-3-fill';
      case 'PorEvento': return 'bi-calendar-event-fill';
      default: return 'bi-lightning-charge-fill';
    }
  }
}