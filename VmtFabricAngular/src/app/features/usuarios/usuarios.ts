import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Rol, Usuario, UsuarioRequest } from '../../api/models';
import { RolService, UsuarioService } from '../../api/services';
import { mensajeDeError } from '../../api/api-error';

@Component({
  imports: [CommonModule, FormsModule],
  selector: 'app-usuarios',
  templateUrl: './usuarios.html',
})
export class Usuarios implements OnInit {
  private readonly api = inject(UsuarioService);
  private readonly rolesApi = inject(RolService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  rows: Usuario[] = [];
  roles: Rol[] = [];
  loading = true;
  saving = false;
  error = '';
  editorOpen = false;
  editingId: number | null = null;
  form: UsuarioRequest = this.emptyForm();

  ngOnInit(): void {
    this.load();
    this.rolesApi.listar().subscribe({
      next: (roles) => { this.roles = roles; this.changeDetector.markForCheck(); },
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

  nombreRol(id: number): string { return this.roles.find((row) => row.rolId === id)?.nombre ?? `Rol #${id}`; }

  create(): void {
    this.editingId = null;
    this.form = this.emptyForm();
    this.editorOpen = true;
    this.error = '';
  }

  edit(row: Usuario): void {
    this.editingId = row.usuarioId;
    this.form = {
      rolId: row.rolId,
      colaboradorId: row.colaboradorId,
      nombreVisible: row.nombreVisible,
      correo: row.correo,
      estado: row.estado
    };
    this.editorOpen = true;
    this.error = '';
  }

  save(): void {
    this.saving = true;
    const payload: UsuarioRequest = { ...this.form };
    if (!payload.clave?.trim()) delete payload.clave;
    const request = this.editingId === null ? this.api.crear(payload) : this.api.actualizar(this.editingId, payload);
    request.subscribe({
      next: () => { this.editorOpen = false; this.saving = false; this.load(); this.changeDetector.markForCheck(); },
      error: (error: unknown) => { this.error = mensajeDeError(error); this.saving = false; this.changeDetector.markForCheck(); }
    });
  }

  remove(row: Usuario): void {
    if (!confirm(`¿Desactivar/eliminar la cuenta de ${row.nombreVisible}?`)) return;
    this.api.eliminar(row.usuarioId).subscribe({
      next: () => this.load(),
      error: (error: unknown) => { this.error = mensajeDeError(error); this.changeDetector.markForCheck(); }
    });
  }

  private emptyForm(): UsuarioRequest {
    return { rolId: 0, nombreVisible: '', correo: '', clave: '', estado: 'ACTIVO' };
  }
}
