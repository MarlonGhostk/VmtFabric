import { HttpErrorResponse } from '@angular/common/http';
import { ApiProblem } from './models';

export function mensajeDeError(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    const problem = error.error as ApiProblem | null;
    if (problem?.errors) {
      return Object.values(problem.errors).flat().join(' ');
    }
    if (problem?.detail) {
      return problem.detail;
    }
    if (error.status === 0) {
      return 'No se pudo conectar con la API. Verifica que VmtFabricApi esté ejecutándose.';
    }
  }
  return 'Ocurrió un error inesperado al comunicarse con la API.';
}
