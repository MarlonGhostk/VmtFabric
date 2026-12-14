import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Tecnologia, TecnologiaRequest } from '../../api/models';
import { TecnologiaService } from '../../api/services';
import { mensajeDeError } from '../../api/api-error';

@Component({
  imports: [CommonModule, FormsModule],
  selector: 'app-tecnologias',
  templateUrl: './tecnologias.html',
})
export class Tecnologias implements OnInit {
  private readonly api = inject(TecnologiaService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  rows: Tecnologia[] = [];
  loading = true;
  saving = false;
  error = '';
  editorOpen = false;
  editingId: number | null = null;
  form: TecnologiaRequest = this.emptyForm();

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

  edit(row: Tecnologia): void {
    this.editingId = row.tecnologiaId;
    this.form = { nombre: row.nombre, categoria: row.categoria, activa: row.activa };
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

  remove(row: Tecnologia): void {
    if (!confirm(`¿Eliminar la tecnología ${row.nombre}?`)) return;
    this.api.eliminar(row.tecnologiaId).subscribe({
      next: () => this.load(),
      error: (error: unknown) => { this.error = mensajeDeError(error); this.changeDetector.markForCheck(); }
    });
  }

  private emptyForm(): TecnologiaRequest { return { nombre: '', activa: true }; }
}
