import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuditoriaEvento } from '../../api/models';
import { AuditoriaEventoService } from '../../api/services';
import { mensajeDeError } from '../../api/api-error';

@Component({
  imports: [CommonModule, FormsModule],
  selector: 'app-reportes',
  templateUrl: './reportes.html',
})
export class Reportes implements OnInit {
  private readonly api = inject(AuditoriaEventoService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  rows: AuditoriaEvento[] = [];
  loading = true;
  error = '';
  entidad = '';
  entidadFiltro = '';
  take = 100;

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading = true;
    this.api.listar({ entidad: this.entidadFiltro || undefined, take: this.take }).subscribe({
      next: (rows) => { this.rows = rows; this.loading = false; this.changeDetector.markForCheck(); },
      error: (error: unknown) => { this.error = mensajeDeError(error); this.loading = false; this.changeDetector.markForCheck(); }
    });
  }

  filtrar(): void {
    this.entidadFiltro = this.entidad.trim();
    this.load();
  }
}
