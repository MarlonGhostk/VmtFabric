import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Colaborador, Evaluacion, EvaluacionRequest } from '../../api/models';
import { ColaboradorService, EvaluacionService } from '../../api/services';
import { mensajeDeError } from '../../api/api-error';

@Component({
  imports: [CommonModule, FormsModule, RouterLink],
  selector: 'app-evaluaciones',
  templateUrl: './evaluaciones.html',
})
export class Evaluaciones implements OnInit {
  private readonly api = inject(EvaluacionService);
  private readonly colaboradoresApi = inject(ColaboradorService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  rows: Evaluacion[] = [];
  colaboradores: Colaborador[] = [];
  loading = true;
  saving = false;
  error = '';
  editorOpen = false;
  editingId: number | null = null;
  form: EvaluacionRequest = this.emptyForm();

  ngOnInit(): void {
    this.load();
    this.colaboradoresApi.listar().subscribe({
      next: (rows) => { this.colaboradores = rows; this.changeDetector.markForCheck(); },
      error: (error: unknown) => { this.error = mensajeDeError(error); this.changeDetector.markForCheck(); }
    });
  }

  load(): void {
    this.loading = true;
    this.api.listar().subscribe({
      next: (rows) => { this.rows = rows; this.loading = false; this.changeDetector.markForCheck(); },
      error: (error: unknown) => { this.error = mensajeDeError(error); this.loading = false; this.changeDetector.markForCheck(); }
    });
  }

  nombreColaborador(id: number): string {
    const row = this.colaboradores.find((item) => item.colaboradorId === id);
    return row ? `${row.nombres} ${row.apellidos}` : `Colaborador #${id}`;
  }

  create(): void {
    this.editingId = null;
    this.form = this.emptyForm();
    this.editorOpen = true;
    this.error = '';
  }

  edit(row: Evaluacion): void {
    this.editingId = row.evaluacionId;
    this.form = {
      codigoEvaluacion: row.codigoEvaluacion,
      colaboradorId: row.colaboradorId,
      evaluadorUsuarioId: row.evaluadorUsuarioId,
      nombreEvaluador: row.nombreEvaluador,
      nombrePrueba: row.nombrePrueba,
      fechaEvaluacion: row.fechaEvaluacion,
      duracionMinutos: row.duracionMinutos,
      calificacion: row.calificacion,
      observaciones: row.observaciones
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

  remove(row: Evaluacion): void {
    if (!confirm(`¿Eliminar la evaluación ${row.codigoEvaluacion}?`)) return;
    this.api.eliminar(row.evaluacionId).subscribe({
      next: () => this.load(),
      error: (error: unknown) => { this.error = mensajeDeError(error); this.changeDetector.markForCheck(); }
    });
  }

  private emptyForm(): EvaluacionRequest {
    return {
      codigoEvaluacion: '',
      colaboradorId: 0,
      nombreEvaluador: '',
      nombrePrueba: '',
      fechaEvaluacion: new Date().toISOString().slice(0, 10),
      duracionMinutos: 60,
      calificacion: 0
    };
  }
}
