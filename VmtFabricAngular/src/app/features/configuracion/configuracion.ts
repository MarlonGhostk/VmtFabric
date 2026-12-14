import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { forkJoin } from 'rxjs';
import { Cargo, Permiso, Rol } from '../../api/models';
import { CargoService, PermisoService, RolService } from '../../api/services';
import { mensajeDeError } from '../../api/api-error';

@Component({
  imports: [CommonModule],
  selector: 'app-configuracion',
  templateUrl: './configuracion.html',
})
export class Configuracion implements OnInit {
  private readonly rolesApi = inject(RolService);
  private readonly permisosApi = inject(PermisoService);
  private readonly cargosApi = inject(CargoService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  roles: Rol[] = [];
  permisos: Permiso[] = [];
  cargos: Cargo[] = [];
  loading = true;
  error = '';

  ngOnInit(): void {
    forkJoin({
      roles: this.rolesApi.listar(),
      permisos: this.permisosApi.listar(),
      cargos: this.cargosApi.listar()
    }).subscribe({
      next: (data) => {
        this.roles = data.roles;
        this.permisos = data.permisos;
        this.cargos = data.cargos;
        this.loading = false;
        this.changeDetector.markForCheck();
      },
      error: (error: unknown) => { this.error = mensajeDeError(error); this.loading = false; this.changeDetector.markForCheck(); }
    });
  }
}
