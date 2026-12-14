// Modelos del API VmtFabric (generados a partir del DDL). Las fechas viajan como string ISO (yyyy-MM-dd / ISO 8601).

/** Respuesta de error estándar del API (ProblemDetails). */
export interface ApiProblem {
  title: string;
  status: number;
  detail?: string;
  correlationId?: string;
  /** Solo en errores de validación 400: campo -> mensajes. */
  errors?: Record<string, string[]>;
}

export interface Rol {
  rolId: number;
  codigo: string;
  nombre: string;
  descripcion: string | null;
  creadoEn: string;
  actualizadoEn: string;
  eliminadoEn: string | null;
}

export interface RolRequest {
  codigo: string;
  nombre: string;
  descripcion?: string | null;
}

export interface Permiso {
  permisoId: number;
  codigo: string;
  nombre: string;
  modulo: string;
  creadoEn: string;
  actualizadoEn: string;
  eliminadoEn: string | null;
}

export interface PermisoRequest {
  codigo: string;
  nombre: string;
  modulo: string;
}

export interface Cargo {
  cargoId: number;
  codigo: string;
  nombre: string;
  descripcion: string | null;
  activo: boolean;
  creadoEn: string;
  actualizadoEn: string;
  eliminadoEn: string | null;
}

export interface CargoRequest {
  codigo: string;
  nombre: string;
  descripcion?: string | null;
  activo?: boolean;
}

export interface Cliente {
  clienteId: number;
  codigo: string | null;
  nombre: string;
  industria: string | null;
  responsable: string | null;
  correo: string;
  telefono: string | null;
  fechaInicioRelacion: string | null;
  tarifaMensual: number | null;
  estado: 'ACTIVO' | 'INACTIVO';
  notas: string | null;
  creadoEn: string;
  actualizadoEn: string;
  eliminadoEn: string | null;
}

export interface ClienteRequest {
  codigo?: string | null;
  nombre: string;
  industria?: string | null;
  responsable?: string | null;
  correo: string;
  telefono?: string | null;
  fechaInicioRelacion?: string | null;
  tarifaMensual?: number | null;
  estado?: 'ACTIVO' | 'INACTIVO';
  notas?: string | null;
}

export interface Tecnologia {
  tecnologiaId: number;
  nombre: string;
  categoria: string | null;
  activa: boolean;
  creadoEn: string;
  actualizadoEn: string;
  eliminadoEn: string | null;
}

export interface TecnologiaRequest {
  nombre: string;
  categoria?: string | null;
  activa?: boolean;
}

export interface Colaborador {
  colaboradorId: number;
  codigoEmpleado: string;
  tipoIdentificacion: 'CEDULA' | 'PASAPORTE' | 'RUC';
  numeroIdentificacion: string;
  nombres: string;
  apellidos: string;
  correoCorporativo: string;
  correoPersonal: string | null;
  telefono: string | null;
  estado: 'ACTIVO' | 'ASIGNADO' | 'EN_BANCA' | 'DESVINCULADO';
  fechaIngreso: string | null;
  fechaDesvinculacion: string | null;
  liderDirectoId: number | null;
  observaciones: string | null;
  creadoEn: string;
  actualizadoEn: string;
  eliminadoEn: string | null;
}

export interface ColaboradorRequest {
  codigoEmpleado: string;
  tipoIdentificacion?: 'CEDULA' | 'PASAPORTE' | 'RUC';
  numeroIdentificacion: string;
  nombres: string;
  apellidos: string;
  correoCorporativo: string;
  correoPersonal?: string | null;
  telefono?: string | null;
  estado?: 'ACTIVO' | 'ASIGNADO' | 'EN_BANCA' | 'DESVINCULADO';
  fechaIngreso?: string | null;
  fechaDesvinculacion?: string | null;
  liderDirectoId?: number | null;
  observaciones?: string | null;
}

export interface Usuario {
  usuarioId: number;
  rolId: number;
  colaboradorId: number | null;
  nombreVisible: string;
  correo: string;
  estado: 'ACTIVO' | 'INACTIVO';
  tieneClave: boolean;
  ultimoAccesoEn: string | null;
  creadoEn: string;
  actualizadoEn: string;
}

export interface UsuarioRequest {
  rolId: number;
  colaboradorId?: number | null;
  nombreVisible: string;
  correo: string;
  /** Obligatoria al crear (mín. 8). Al actualizar, si se omite se conserva la actual. */
  clave?: string | null;
  estado?: 'ACTIVO' | 'INACTIVO';
}

export interface DocumentoColaborador {
  documentoColaboradorId: number;
  colaboradorId: number;
  cargadoPorUsuarioId: number | null;
  tipoDocumento: 'CV' | 'CEDULA' | 'CONTRATO' | 'CERTIFICADO' | 'OTRO';
  nombreArchivo: string;
  rutaAlmacenamiento: string;
  tipoContenido: string | null;
  tamanoBytes: number | null;
  huellaSha256: string | null;
  creadoEn: string;
  actualizadoEn: string;
  eliminadoEn: string | null;
}

export interface DocumentoColaboradorRequest {
  colaboradorId: number;
  cargadoPorUsuarioId?: number | null;
  tipoDocumento: 'CV' | 'CEDULA' | 'CONTRATO' | 'CERTIFICADO' | 'OTRO';
  nombreArchivo: string;
  rutaAlmacenamiento: string;
  tipoContenido?: string | null;
  tamanoBytes?: number | null;
  huellaSha256?: string | null;
}

export interface Asignacion {
  asignacionId: number;
  colaboradorId: number;
  clienteId: number;
  cargoId: number;
  liderAsignacionId: number | null;
  asignadoPorUsuarioId: number | null;
  nivelSeniority: 'Junior' | 'Semi Senior' | 'Senior' | 'Lead';
  tarifaMensualAsignada: number | null;
  estado: 'PLANIFICADA' | 'ACTIVA' | 'FINALIZADA' | 'CANCELADA';
  fechaIngreso: string;
  fechaSalida: string | null;
  fechaFinContrato: string | null;
  funcionesInicio: string | null;
  funcionesActuales: string | null;
  calificacion: number | null;
  creadoEn: string;
  actualizadoEn: string;
  eliminadoEn: string | null;
}

export interface AsignacionRequest {
  colaboradorId: number;
  clienteId: number;
  cargoId: number;
  liderAsignacionId?: number | null;
  asignadoPorUsuarioId?: number | null;
  nivelSeniority: 'Junior' | 'Semi Senior' | 'Senior' | 'Lead';
  tarifaMensualAsignada?: number | null;
  estado?: 'PLANIFICADA' | 'ACTIVA' | 'FINALIZADA' | 'CANCELADA';
  fechaIngreso: string;
  fechaSalida?: string | null;
  fechaFinContrato?: string | null;
  funcionesInicio?: string | null;
  funcionesActuales?: string | null;
  calificacion?: number | null;
}

export interface PlanCarrera {
  planCarreraId: number;
  colaboradorId: number;
  cargoObjetivoId: number | null;
  mentorId: number | null;
  modoAvance: 'MANUAL' | 'AUTOMATICO';
  porcentajeAvance: number;
  proximoObjetivo: string;
  urlPlanHabilidades: string | null;
  fechaAsignacion: string;
  fechaObjetivo: string | null;
  estado: 'ACTIVO' | 'COMPLETADO' | 'ARCHIVADO';
  creadoEn: string;
  actualizadoEn: string;
  eliminadoEn: string | null;
}

export interface PlanCarreraRequest {
  colaboradorId: number;
  cargoObjetivoId?: number | null;
  mentorId?: number | null;
  modoAvance?: 'MANUAL' | 'AUTOMATICO';
  porcentajeAvance?: number;
  proximoObjetivo: string;
  urlPlanHabilidades?: string | null;
  fechaAsignacion?: string;
  fechaObjetivo?: string | null;
  estado?: 'ACTIVO' | 'COMPLETADO' | 'ARCHIVADO';
}

export interface PlanCarreraHito {
  planCarreraHitoId: number;
  planCarreraId: number;
  tipoHito: 'OBJETIVO' | 'CURSO' | 'CERTIFICACION' | 'PROMOCION' | 'OTRO';
  titulo: string;
  descripcion: string | null;
  fechaObjetivo: string | null;
  fechaCompletado: string | null;
  porcentajeAvance: number;
  estado: 'PENDIENTE' | 'EN_PROGRESO' | 'COMPLETADO' | 'CANCELADO';
  orden: number;
  creadoEn: string;
  actualizadoEn: string;
}

export interface PlanCarreraHitoRequest {
  planCarreraId: number;
  tipoHito: 'OBJETIVO' | 'CURSO' | 'CERTIFICACION' | 'PROMOCION' | 'OTRO';
  titulo: string;
  descripcion?: string | null;
  fechaObjetivo?: string | null;
  fechaCompletado?: string | null;
  porcentajeAvance?: number;
  estado?: 'PENDIENTE' | 'EN_PROGRESO' | 'COMPLETADO' | 'CANCELADO';
  orden?: number;
}

export interface Evaluacion {
  evaluacionId: number;
  codigoEvaluacion: string;
  colaboradorId: number;
  evaluadorUsuarioId: number | null;
  nombreEvaluador: string;
  nombrePrueba: string;
  fechaEvaluacion: string;
  duracionMinutos: number;
  calificacion: number;
  observaciones: string | null;
  creadoEn: string;
  actualizadoEn: string;
  eliminadoEn: string | null;
}

export interface EvaluacionRequest {
  codigoEvaluacion: string;
  colaboradorId: number;
  evaluadorUsuarioId?: number | null;
  nombreEvaluador: string;
  nombrePrueba: string;
  fechaEvaluacion: string;
  duracionMinutos: number;
  calificacion: number;
  observaciones?: string | null;
}

export interface EvaluacionTema {
  evaluacionTemaId: number;
  evaluacionId: number;
  tema: string;
  respuestasCorrectas: number;
  totalPreguntas: number;
  comentario: string | null;
  orden: number;
}

export interface EvaluacionTemaRequest {
  evaluacionId: number;
  tema: string;
  respuestasCorrectas: number;
  totalPreguntas: number;
  comentario?: string | null;
  orden?: number;
}

export interface AuditoriaEvento {
  auditoriaEventoId: number;
  usuarioId: number | null;
  entidad: string;
  entidadId: number | null;
  accion: string;
  datosAnterioresJson: string | null;
  datosNuevosJson: string | null;
  motivo: string | null;
  creadoEn: string;
}

export interface RolPermiso {
  rolId: number;
  permisoId: number;
  creadoEn: string;
}

export interface RolPermisoRequest {
  rolId: number;
  permisoId: number;
}

export interface ColaboradorTecnologia {
  colaboradorId: number;
  tecnologiaId: number;
  nivel: number;
  ultimaEvaluacion: string | null;
  fuente: string | null;
  actualizadoEn: string;
}

export interface ColaboradorTecnologiaRequest {
  colaboradorId: number;
  tecnologiaId: number;
  nivel: number;
  ultimaEvaluacion?: string | null;
  fuente?: string | null;
}

export interface AsignacionTecnologia {
  asignacionId: number;
  tecnologiaId: number;
  orden: number;
  creadoEn: string;
}

export interface AsignacionTecnologiaRequest {
  asignacionId: number;
  tecnologiaId: number;
  orden?: number;
}

/** Fila de la vista v_colaborador_resumen (solo lectura). */
export interface ColaboradorResumen {
  colaboradorId: number;
  codigoEmpleado: string;
  nombreCompleto: string;
  tipoIdentificacion: string;
  numeroIdentificacion: string;
  correoCorporativo: string;
  estado: string;
  asignacionActivaId: number | null;
  clienteActualId: number | null;
  clienteActual: string | null;
  cargoActualId: number | null;
  cargoActual: string | null;
  nivelActual: string | null;
  fechaInicioAsignacion: string | null;
  fechaFinContrato: string | null;
  diasParaVencer: number | null;
  planCarreraActivoId: number | null;
  modoAvancePlanCarrera: string | null;
  avancePlanCarrera: number | null;
  proximoObjetivo: string | null;
}
