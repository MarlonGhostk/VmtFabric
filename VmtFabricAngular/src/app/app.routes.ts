import { Routes } from '@angular/router';
import { Analisis } from './features/analisis/analisis';
import { Clientes } from './features/clientes/clientes';
import { Colaboradores } from './features/colaboradores/colaboradores';
import { Configuracion } from './features/configuracion/configuracion';
import { Dashboard } from './features/dashboard/dashboard';
import { Evaluaciones } from './features/evaluaciones/evaluaciones';
import { Temas } from './features/evaluaciones/temas/temas';
import { PlanCarrera } from './features/plan-carrera/plan-carrera';
import { Hitos } from './features/plan-carrera/hitos/hitos';
import { Reportes } from './features/reportes/reportes';
import { Tecnologias } from './features/tecnologias/tecnologias';
import { Usuarios } from './features/usuarios/usuarios';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
  { path: 'dashboard', component: Dashboard },
  { path: 'colaboradores', component: Colaboradores },
  { path: 'clientes', component: Clientes },
  { path: 'plan-de-carrera', component: PlanCarrera },
  { path: 'plan-de-carrera/:id/hitos', component: Hitos },
  { path: 'evaluaciones', component: Evaluaciones },
  { path: 'evaluaciones/:id/temas', component: Temas },
  { path: 'analisis', component: Analisis },
  { path: 'reportes', component: Reportes },
  { path: 'usuarios', component: Usuarios },
  { path: 'tecnologias', component: Tecnologias },
  { path: 'configuracion', component: Configuracion },
  { path: '**', redirectTo: 'dashboard' }
];
