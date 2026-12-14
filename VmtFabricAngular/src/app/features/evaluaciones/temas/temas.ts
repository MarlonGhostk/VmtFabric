import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { EvaluacionTema, EvaluacionTemaRequest } from '../../../api/models';
import { EvaluacionTemaService } from '../../../api/services';
import { mensajeDeError } from '../../../api/api-error';

@Component({
  imports: [CommonModule, FormsModule, RouterLink],
  selector: 'app-temas',
  templateUrl: './temas.html',
})
export class Temas implements OnInit {
  private readonly api = inject(EvaluacionTemaService);
  private readonly route = inject(ActivatedRoute);
  private readonly changeDetector = inject(ChangeDetectorRef);

  evaluacionId = 0;
  rows: EvaluacionTema[] = [];
  loading = true;
  editorOpen = false;
  editingId: number | null = null;
  saving = false;
  error = '';
  form: EvaluacionTemaRequest = this.emptyForm();

  ngOnInit(): void {
    this.evaluacionId = Number(this.route.snapshot.paramMap.get('id'));
    if (!Number.isInteger(this.evaluacionId) || this.evaluacionId < 1) {
      this.error = 'El identificador de la evaluación no es válido.';
      this.loading = false;
      return;
    }
    this.load();
  }

  load(): void {
    this.api.listar({ evaluacionId: this.evaluacionId }).subscribe({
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

  edit(row: EvaluacionTema): void {
    this.editingId = row.evaluacionTemaId;
    this.form = {
      evaluacionId: row.evaluacionId,
      tema: row.tema,
      respuestasCorrectas: row.respuestasCorrectas,
      totalPreguntas: row.totalPreguntas,
      comentario: row.comentario,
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

  remove(row: EvaluacionTema): void {
    if (!confirm(`¿Eliminar el tema "${row.tema}"?`)) return;
    this.api.eliminar(row.evaluacionTemaId).subscribe({
      next: () => this.load(),
      error: (error: unknown) => { this.error = mensajeDeError(error); this.changeDetector.markForCheck(); }
    });
  }

  private emptyForm(): EvaluacionTemaRequest {
    return { evaluacionId: this.evaluacionId, tema: '', respuestasCorrectas: 0, totalPreguntas: 1, orden: 1 };
  }
}
