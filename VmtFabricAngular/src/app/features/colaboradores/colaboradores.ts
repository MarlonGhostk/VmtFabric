import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { Colaborador, ColaboradorRequest } from '../../api/models';
import { ColaboradorService } from '../../api/services';
import { mensajeDeError } from '../../api/api-error';

@Component({
  imports: [CommonModule, FormsModule],
  selector: 'app-colaboradores',
  templateUrl: './colaboradores.html',
})
export class Colaboradores implements OnInit {
  private readonly api = inject(ColaboradorService);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly changeDetector = inject(ChangeDetectorRef);

  rows: Colaborador[] = [];
  loading = true;
  saving = false;
  error = '';
  searchTerm = '';
  statusFilter = '';
  editingId: number | null = null;
  editorOpen = false;
  form: ColaboradorRequest = this.emptyForm();

  get filteredRows(): Colaborador[] {
    const needle = this.searchTerm.trim().toLocaleLowerCase();
    return this.rows.filter((row) => {
      const matchesSearch = !needle || `${row.codigoEmpleado} ${row.nombres} ${row.apellidos} ${row.numeroIdentificacion} ${row.correoCorporativo}`.toLocaleLowerCase().includes(needle);
      return matchesSearch && (!this.statusFilter || row.estado === this.statusFilter);
    });
  }

  ngOnInit(): void {
    this.route.queryParamMap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      this.searchTerm = params.get('q') ?? '';
    });
    this.load();
  }

  load(): void {
    this.loading = true;
    this.api.listar().subscribe({
      next: (rows) => { this.rows = rows; this.loading = false; this.changeDetector.markForCheck(); },
      error: (error: unknown) => { this.error = mensajeDeError(error); this.loading = false; this.changeDetector.markForCheck(); }
    });
  }

  create(): void {
    this.editingId = null;
    this.form = this.emptyForm();
    this.error = '';
    this.editorOpen = true;
  }

  edit(row: Colaborador): void {
    this.editingId = row.colaboradorId;
    this.form = {
      codigoEmpleado: row.codigoEmpleado,
      tipoIdentificacion: row.tipoIdentificacion,
      numeroIdentificacion: row.numeroIdentificacion,
      nombres: row.nombres,
      apellidos: row.apellidos,
      correoCorporativo: row.correoCorporativo,
      correoPersonal: row.correoPersonal,
      telefono: row.telefono,
      estado: row.estado,
      fechaIngreso: row.fechaIngreso,
      fechaDesvinculacion: row.fechaDesvinculacion,
      liderDirectoId: row.liderDirectoId,
      observaciones: row.observaciones
    };
    this.error = '';
    this.editorOpen = true;
  }

  save(): void {
    this.saving = true;
    this.error = '';
    const request = this.editingId === null
      ? this.api.crear(this.form)
      : this.api.actualizar(this.editingId, this.form);
    request.subscribe({
      next: () => { this.editorOpen = false; this.saving = false; this.load(); this.changeDetector.markForCheck(); },
      error: (error: unknown) => { this.error = mensajeDeError(error); this.saving = false; this.changeDetector.markForCheck(); }
    });
  }

  remove(row: Colaborador): void {
    if (!confirm(`¿Eliminar a ${row.nombres} ${row.apellidos}?`)) return;
    this.api.eliminar(row.colaboradorId).subscribe({
      next: () => this.load(),
      error: (error: unknown) => { this.error = mensajeDeError(error); this.changeDetector.markForCheck(); }
    });
  }

  private emptyForm(): ColaboradorRequest {
    return {
      codigoEmpleado: '',
      tipoIdentificacion: 'CEDULA',
      numeroIdentificacion: '',
      nombres: '',
      apellidos: '',
      correoCorporativo: '',
      estado: 'EN_BANCA'
    };
  }
}
