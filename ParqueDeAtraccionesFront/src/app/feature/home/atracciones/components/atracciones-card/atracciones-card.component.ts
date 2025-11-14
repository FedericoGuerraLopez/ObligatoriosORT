import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import { Atraccion } from '../../../../../shared/atraccion/models/atraccion.models';

@Component({
  selector: 'app-atraccion-card',
  standalone: true,
  templateUrl: './atracciones-card.component.html',
  styleUrls: ['./atracciones-card.component.css']
})
export class AtraccionCardComponent implements OnInit {
  @Input() atraccion!: Atraccion;
  @Output() delete = new EventEmitter<Atraccion>();
  @Output() edit = new EventEmitter<Atraccion>();
  @Output() modify = new EventEmitter<Atraccion>();

  ngOnInit(): void {
  }

  onDelete(): void {
    this.delete.emit(this.atraccion);
  }

  onEdit(): void {
    this.edit.emit(this.atraccion);
  }

  onModify(): void {
    this.modify.emit(this.atraccion);
  }
}