import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { Asignacion, AuditoriaEvento, Cliente, Colaborador, Evaluacion } from '../../api/models';
import { AsignacionService, AuditoriaEventoService, ClienteService, ColaboradorService, EvaluacionService } from '../../api/services';
import { mensajeDeError } from '../../api/api-error';

@Component({
  imports: [CommonModule, RouterLink],
  selector: 'app-dashboard',
  templateUrl: './dashboard.html',
})
export class Dashboard implements OnInit {
  private readonly colaboradoresApi = inject(ColaboradorService);
  private readonly clientesApi = inject(ClienteService);
  private readonly asignacionesApi = inject(AsignacionService);
  private readonly evaluacionesApi = inject(EvaluacionService);
  private readonly auditoriaApi = inject(AuditoriaEventoService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  colaboradores: Colaborador[] = [];
  clientes: Cliente[] = [];
  asignaciones: Asignacion[] = [];
  evaluaciones: Evaluacion[] = [];
  actividad: AuditoriaEvento[] = [];
  loading = true;
  error = '';

  get asignados(): number { return this.colaboradores.filter((row) => row.estado === 'ASIGNADO').length; }
  get enBanca(): number { return this.colaboradores.filter((row) => row.estado === 'EN_BANCA').length; }
  get clientesActivos(): number { return this.clientes.filter((row) => row.estado === 'ACTIVO').length; }
  get promedioEvaluacion(): number {
    return this.evaluaciones.length
      ? this.evaluaciones.reduce((total, row) => total + row.calificacion, 0) / this.evaluaciones.length
      : 0;
  }

  get clientChart(): { name: string; count: number; height: number }[] {
    const counts = new Map<number, number>();
    for (const assignment of this.asignaciones.filter((row) => row.estado === 'ACTIVA')) {
      counts.set(assignment.clienteId, (counts.get(assignment.clienteId) ?? 0) + 1);
    }
    const rows = [...counts.entries()]
      .map(([id, count]) => ({ name: this.clientes.find((client) => client.clienteId === id)?.nombre ?? `Cliente #${id}`, count }))
      .sort((a, b) => b.count - a.count)
      .slice(0, 5);
    const max = Math.max(1, ...rows.map((row) => row.count));
    return rows.map((row) => ({ ...row, height: Math.max(8, Math.round((row.count / max) * 100)) }));
  }

  ngOnInit(): void {
    forkJoin({
      colaboradores: this.colaboradoresApi.listar(),
      clientes: this.clientesApi.listar(),
      asignaciones: this.asignacionesApi.listar(),
      evaluaciones: this.evaluacionesApi.listar(),
      actividad: this.auditoriaApi.listar({ take: 5 })
    }).subscribe({
      next: (data) => {
        this.colaboradores = data.colaboradores;
        this.clientes = data.clientes;
        this.asignaciones = data.asignaciones;
        this.evaluaciones = data.evaluaciones;
        this.actividad = data.actividad;
        this.loading = false;
        this.changeDetector.markForCheck();
      },
      error: (error: unknown) => { this.error = mensajeDeError(error); this.loading = false; this.changeDetector.markForCheck(); }
    });
  }
}
