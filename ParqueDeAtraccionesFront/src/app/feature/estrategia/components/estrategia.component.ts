import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NavbarComponent } from '../../../feature/home/navegador/Navbar.component';
import { EstrategiaService } from '../services/estrategia.servicio';
import { AtraccionService } from '../../../feature/home/atracciones/services/atraccion.service';
import { EstrategiaResponse, EstrategiaTipo, EstrategiaRequest } from '../models/estrategia';
import { Atraccion } from '../../../shared/atraccion/models/atraccion.models';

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

  estrategiaActiva = signal<EstrategiaResponse | null>(null);
  mostrarModal = signal(false);
  tipoSeleccionado = signal('');
  atracciones = signal<Atraccion[]>([]);
  atraccionesSeleccionadas = signal<string[]>([]);
  puntosBonificacion = signal(120);
  ventanaMinutos = signal(15);
  cargando = signal(false);
  error = signal('');

  estrategiasTipos: EstrategiaTipo[] = [
    {
      tipo: 'PorAtraccion',
      nombre: 'Por Atracción',
      descripcion: 'Otorga puntos fijos al visitar cada atracción'
    },
    {
      tipo: 'PorCombo',
      nombre: 'Por Combo',
      descripcion: 'Otorga puntos extra al visitar un conjunto específico atracciones en un tiempo determinado'
    },
    {
      tipo: 'PorEvento',
      nombre: 'Por Evento',
      descripcion: 'Otorga puntos extra al visitar atracciones que pertenecen a un evento temático (se requiere utilizar un ticket del evento, el general no da la bonificación)'
    }
  ];

  ngOnInit(): void {
    this.cargarEstrategiaActiva();
    this.cargarAtracciones();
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

    const request: EstrategiaRequest = {
      tipoEstrategia: tipo
    };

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
          mensajeError = `Error 403: No tienes permisos de administrador. 
            Sin embargo, tu sesión SÍ tiene el rol. 
            Detalles: ${JSON.stringify(err.error)}`;
        } else if (err.status === 401) {
          mensajeError = 'Error 401: Tu sesión ha expirado. Por favor, vuelve a iniciar sesión.';
        } else if (err.status === 400) {
          mensajeError = `Error 400: Datos inválidos. ${err.error || err.message}`;
        } else if (err.status === 500) {
          mensajeError = `Error 500: Error en el servidor. ${err.error || err.message}`;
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
    const estrategia = this.estrategiasTipos.find(e => nombre.includes(e.tipo));
    return estrategia ? estrategia.nombre : nombre;
  }
}