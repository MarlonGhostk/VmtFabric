import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { PlanCarreraHito, PlanCarreraHitoRequest } from '../../../api/models';
import { PlanCarreraHitoService } from '../../../api/services';
import { mensajeDeError } from '../../../api/api-error';

@Component({
  imports: [CommonModule, FormsModule, RouterLink],
  selector: 'app-hitos',
  templateUrl: './hitos.html',
})
export class Hitos implements OnInit {
  private readonly api = inject(PlanCarreraHitoService);
  private readonly route = inject(ActivatedRoute);
  private readonly changeDetector = inject(ChangeDetectorRef);

  planId = 0;
  rows: PlanCarreraHito[] = [];
  loading = true;
  editorOpen = false;
  editingId: number | null = null;
  saving = false;
  error = '';
  form: PlanCarreraHitoRequest = this.emptyForm();

  ngOnInit(): void {
    this.planId = Number(this.route.snapshot.paramMap.get('id'));
    if (!Number.isInteger(this.planId) || this.planId < 1) {
      this.error = 'El identificador del plan no es válido.';
      this.loading = false;
      return;
    }
    this.load();
  }

  load(): void {
    this.api.listar({ planCarreraId: this.planId }).subscribe({
      next: (rows) => { this.rows = rows; this.loading = false; this.changeDetector.markForCheck(); },
      error: (error: unknown) => { this.error = mensajeDeError(error); this.loading = false; this.changeDetector.markForCheck(); }
    });
  }

  create(): void {
    this.editingId = null;
    this.form = this.emptyForm();
    this.editorOpen = true;
    this.error = '';
  }

  edit(row: PlanCarreraHito): void {
    this.editingId = row.planCarreraHitoId;
    this.form = {
      planCarreraId: row.planCarreraId,
      tipoHito: row.tipoHito,
      titulo: row.titulo,
      descripcion: row.descripcion,
      fechaObjetivo: row.fechaObjetivo,
      fechaCompletado: row.fechaCompletado,
      porcentajeAvance: row.porcentajeAvance,
      estado: row.estado,
      orden: row.orden
    };
    this.editorOpen = true;
    this.error = '';
  }

  save(): void {
    this.saving = true;
    const request = this.editingId === null ? this.api.crear(this.form) : this.api.actualizar(this.editingId, this.form);
    request.subscribe({
      next: () => { this.editorOpen = false; this.saving = false; this.load(); this.changeDetector.markForCheck(); },
      error: (error: unknown) => { this.error = mensajeDeError(error); this.saving = false; this.changeDetector.markForCheck(); }
    });
  }

  remove(row: PlanCarreraHito): void {
    if (!confirm(`¿Eliminar el hito "${row.titulo}"?`)) return;
    this.api.eliminar(row.planCarreraHitoId).subscribe({
      next: () => this.load(),
      error: (error: unknown) => { this.error = mensajeDeError(error); this.changeDetector.markForCheck(); }
    });
  }

  private emptyForm(): PlanCarreraHitoRequest {
    return { planCarreraId: this.planId, tipoHito: 'OBJETIVO', titulo: '', estado: 'PENDIENTE', porcentajeAvance: 0, orden: 1 };
  }
}
