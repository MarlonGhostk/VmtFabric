import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { forkJoin } from 'rxjs';
import { Asignacion, ColaboradorResumen, Evaluacion } from '../../api/models';
import { AsignacionService, ColaboradorResumenService, EvaluacionService } from '../../api/services';
import { mensajeDeError } from '../../api/api-error';

@Component({
  imports: [CommonModule],
  selector: 'app-analisis',
  templateUrl: './analisis.html',
})
export class Analisis implements OnInit {
  private readonly resumenApi = inject(ColaboradorResumenService);
  private readonly asignacionesApi = inject(AsignacionService);
  private readonly evaluacionesApi = inject(EvaluacionService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  resumen: ColaboradorResumen[] = [];
  asignaciones: Asignacion[] = [];
  evaluaciones: Evaluacion[] = [];
  loading = true;
  error = '';

  get asignados(): number { return this.resumen.filter((row) => row.estado === 'ASIGNADO').length; }
  get enBanca(): number { return this.resumen.filter((row) => row.estado === 'EN_BANCA').length; }
  get proximosVencimientos(): number { return this.resumen.filter((row) => row.diasParaVencer !== null && row.diasParaVencer >= 0 && row.diasParaVencer <= 30).length; }
  get promedioEvaluacion(): number {
    return this.evaluaciones.length ? this.evaluaciones.reduce((sum, row) => sum + row.calificacion, 0) / this.evaluaciones.length : 0;
  }
  get clientesConAsignacion(): number { return new Set(this.asignaciones.filter((row) => row.estado === 'ACTIVA').map((row) => row.clienteId)).size; }

  ngOnInit(): void {
    forkJoin({
      resumen: this.resumenApi.listar(),
      asignaciones: this.asignacionesApi.listar(),
      evaluaciones: this.evaluacionesApi.listar()
    }).subscribe({
      next: (data) => {
        this.resumen = data.resumen;
        this.asignaciones = data.asignaciones;
        this.evaluaciones = data.evaluaciones;
        this.loading = false;
        this.changeDetector.markForCheck();
      },
      error: (error: unknown) => { this.error = mensajeDeError(error); this.loading = false; this.changeDetector.markForCheck(); }
    });
  }
}
