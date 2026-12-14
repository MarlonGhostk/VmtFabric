import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Cliente, ClienteRequest } from '../../api/models';
import { ClienteService } from '../../api/services';
import { mensajeDeError } from '../../api/api-error';

@Component({
  imports: [CommonModule, FormsModule],
  selector: 'app-clientes',
  templateUrl: './clientes.html',
})
export class Clientes implements OnInit {
  private readonly api = inject(ClienteService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  rows: Cliente[] = [];
  loading = true;
  saving = false;
  error = '';
  searchTerm = '';
  editorOpen = false;
  editingId: number | null = null;
  form: ClienteRequest = this.emptyForm();

  get filteredRows(): Cliente[] {
    const needle = this.searchTerm.trim().toLocaleLowerCase();
    return this.rows.filter((row) => !needle || `${row.nombre} ${row.codigo ?? ''} ${row.correo} ${row.industria ?? ''}`.toLocaleLowerCase().includes(needle));
  }

  ngOnInit(): void { this.load(); }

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
    this.editorOpen = true;
    this.error = '';
  }

  edit(row: Cliente): void {
    this.editingId = row.clienteId;
    this.form = {
      codigo: row.codigo,
      nombre: row.nombre,
      industria: row.industria,
      responsable: row.responsable,
      correo: row.correo,
      telefono: row.telefono,
      fechaInicioRelacion: row.fechaInicioRelacion,
      tarifaMensual: row.tarifaMensual,
      estado: row.estado,
      notas: row.notas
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

  remove(row: Cliente): void {
    if (!confirm(`¿Eliminar al cliente ${row.nombre}?`)) return;
    this.api.eliminar(row.clienteId).subscribe({
      next: () => this.load(),
      error: (error: unknown) => { this.error = mensajeDeError(error); this.changeDetector.markForCheck(); }
    });
  }

  private emptyForm(): ClienteRequest {
    return { nombre: '', correo: '', estado: 'ACTIVO' };
  }
}
