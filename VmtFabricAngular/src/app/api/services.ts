import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from './api.config';
import { CrudService, Filtros, RelacionService } from './crud.service';
import { Asignacion, AsignacionRequest, AsignacionTecnologia, AsignacionTecnologiaRequest, AuditoriaEvento, Cargo, CargoRequest, Cliente, ClienteRequest, Colaborador, ColaboradorRequest, ColaboradorResumen, ColaboradorTecnologia, ColaboradorTecnologiaRequest, DocumentoColaborador, DocumentoColaboradorRequest, Evaluacion, EvaluacionRequest, EvaluacionTema, EvaluacionTemaRequest, Permiso, PermisoRequest, PlanCarrera, PlanCarreraHito, PlanCarreraHitoRequest, PlanCarreraRequest, Rol, RolPermiso, RolPermisoRequest, RolRequest, Tecnologia, TecnologiaRequest, Usuario, UsuarioRequest } from './models';

// Un servicio por tabla: inyéctalos con inject(ClienteService), etc.

@Injectable({ providedIn: 'root' })
export class RolService extends CrudService<Rol, RolRequest> {
  constructor() { super('rol'); }
}

@Injectable({ providedIn: 'root' })
export class PermisoService extends CrudService<Permiso, PermisoRequest> {
  constructor() { super('permiso'); }
}

@Injectable({ providedIn: 'root' })
export class CargoService extends CrudService<Cargo, CargoRequest> {
  constructor() { super('cargo'); }
}

@Injectable({ providedIn: 'root' })
export class ClienteService extends CrudService<Cliente, ClienteRequest> {
  constructor() { super('cliente'); }
}

@Injectable({ providedIn: 'root' })
export class TecnologiaService extends CrudService<Tecnologia, TecnologiaRequest> {
  constructor() { super('tecnologia'); }
}

@Injectable({ providedIn: 'root' })
export class ColaboradorService extends CrudService<Colaborador, ColaboradorRequest> {
  constructor() { super('colaborador'); }
}

@Injectable({ providedIn: 'root' })
export class DocumentoColaboradorService extends CrudService<DocumentoColaborador, DocumentoColaboradorRequest> {
  constructor() { super('documento_colaborador'); }
}

@Injectable({ providedIn: 'root' })
export class AsignacionService extends CrudService<Asignacion, AsignacionRequest> {
  constructor() { super('asignacion'); }
}

@Injectable({ providedIn: 'root' })
export class PlanCarreraService extends CrudService<PlanCarrera, PlanCarreraRequest> {
  constructor() { super('plan_carrera'); }
}

@Injectable({ providedIn: 'root' })
export class PlanCarreraHitoService extends CrudService<PlanCarreraHito, PlanCarreraHitoRequest> {
  constructor() { super('plan_carrera_hito'); }
}

@Injectable({ providedIn: 'root' })
export class EvaluacionService extends CrudService<Evaluacion, EvaluacionRequest> {
  constructor() { super('evaluacion'); }
}

@Injectable({ providedIn: 'root' })
export class EvaluacionTemaService extends CrudService<EvaluacionTema, EvaluacionTemaRequest> {
  constructor() { super('evaluacion_tema'); }
}

@Injectable({ providedIn: 'root' })
export class UsuarioService extends CrudService<Usuario, UsuarioRequest> {
  constructor() { super('usuario'); }
}

@Injectable({ providedIn: 'root' })
export class RolPermisoService {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_URL)}/rol_permiso`;

  listar(filtros?: Filtros): Observable<RolPermiso[]> {
    let params = new HttpParams();
    for (const [key, value] of Object.entries(filtros ?? {})) {
      if (value !== null && value !== undefined && value !== '') params = params.set(key, String(value));
    }
    return this.http.get<RolPermiso[]>(this.url, { params });
  }

  crear(datos: RolPermisoRequest): Observable<RolPermiso> {
    return this.http.post<RolPermiso>(this.url, datos);
  }

  eliminar(rolId: number, permisoId: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${rolId}/${permisoId}`);
  }
}

@Injectable({ providedIn: 'root' })
export class ColaboradorTecnologiaService extends RelacionService<ColaboradorTecnologia, ColaboradorTecnologiaRequest> {
  constructor() { super('colaborador_tecnologia'); }
}

@Injectable({ providedIn: 'root' })
export class AsignacionTecnologiaService extends RelacionService<AsignacionTecnologia, AsignacionTecnologiaRequest> {
  constructor() { super('asignacion_tecnologia'); }
}

@Injectable({ providedIn: 'root' })
export class AuditoriaEventoService {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_URL)}/auditoria_evento`;

  /** Solo lectura. take: 1-1000 (por defecto 200). */
  listar(filtros: { entidad?: string; entidadId?: number; usuarioId?: number; take?: number } = {}): Observable<AuditoriaEvento[]> {
    let params = new HttpParams();
    for (const [k, v] of Object.entries(filtros)) if (v !== undefined && v !== null) params = params.set(k, String(v));
    return this.http.get<AuditoriaEvento[]>(this.url, { params });
  }

  obtener(id: number): Observable<AuditoriaEvento> {
    return this.http.get<AuditoriaEvento>(`${this.url}/${id}`);
  }
}

@Injectable({ providedIn: 'root' })
export class ColaboradorResumenService {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_URL)}/colaborador/resumen`;

  listar(filtros: { estado?: string; clienteId?: number } = {}): Observable<ColaboradorResumen[]> {
    let params = new HttpParams();
    for (const [k, v] of Object.entries(filtros)) if (v !== undefined && v !== null) params = params.set(k, String(v));
    return this.http.get<ColaboradorResumen[]>(this.url, { params });
  }

  obtener(colaboradorId: number): Observable<ColaboradorResumen> {
    return this.http.get<ColaboradorResumen>(`${this.url}/${colaboradorId}`);
  }
}
