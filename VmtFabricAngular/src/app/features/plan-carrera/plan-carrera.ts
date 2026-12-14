import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Cargo, Colaborador, PlanCarrera as PlanCarreraModel, PlanCarreraRequest } from '../../api/models';
import { CargoService, ColaboradorService, PlanCarreraService } from '../../api/services';
import { mensajeDeError } from '../../api/api-error';

@Component({
  imports: [CommonModule, FormsModule, RouterLink],
  selector: 'app-plan-carrera',
  templateUrl: './plan-carrera.html',
})
export class PlanCarrera implements OnInit {
  private readonly api = inject(PlanCarreraService);
  private readonly colaboradoresApi = inject(ColaboradorService);
  private readonly cargosApi = inject(CargoService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  rows: PlanCarreraModel[] = [];
  colaboradores: Colaborador[] = [];
  cargos: Cargo[] = [];
  loading = true;
  saving = false;
  error = '';
  editorOpen = false;
  editingId: number | null = null;
  form: PlanCarreraRequest = this.emptyForm();

  ngOnInit(): void {
    this.load();
    this.colaboradoresApi.listar().subscribe({
      next: (rows) => { this.colaboradores = rows; this.changeDetector.markForCheck(); },
      error: (error: unknown) => { this.error = mensajeDeError(error); this.changeDetector.markForCheck(); }
    });
    this.cargosApi.listar().subscribe({
      next: (rows) => { this.cargos = rows; this.changeDetector.markForCheck(); },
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
    const person = this.colaboradores.find((row) => row.colaboradorId === id);
    return person ? `${person.nombres} ${person.apellidos}` : `Colaborador #${id}`;
  }

  create(): void {
    this.editingId = null;
    this.form = this.emptyForm();
    this.editorOpen = true;
    this.error = '';
  }

  edit(row: PlanCarreraModel): void {
    this.editingId = row.planCarreraId;
    this.form = {
      colaboradorId: row.colaboradorId,
      cargoObjetivoId: row.cargoObjetivoId,
      mentorId: row.mentorId,
      modoAvance: row.modoAvance,
      porcentajeAvance: row.porcentajeAvance,
      proximoObjetivo: row.proximoObjetivo,
      urlPlanHabilidades: row.urlPlanHabilidades,
      fechaAsignacion: row.fechaAsignacion,
      fechaObjetivo: row.fechaObjetivo,
      estado: row.estado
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

  remove(row: PlanCarreraModel): void {
    if (!confirm(`¿Archivar/eliminar el plan de ${this.nombreColaborador(row.colaboradorId)}?`)) return;
    this.api.eliminar(row.planCarreraId).subscribe({
      next: () => this.load(),
      error: (error: unknown) => { this.error = mensajeDeError(error); this.changeDetector.markForCheck(); }
    });
  }

  private emptyForm(): PlanCarreraRequest {
    return { colaboradorId: 0, modoAvance: 'MANUAL', porcentajeAvance: 0, proximoObjetivo: '', estado: 'ACTIVO' };
  }
}
