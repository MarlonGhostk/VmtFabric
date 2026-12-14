import { InjectionToken } from '@angular/core';

/** URL base del API. Cámbiala por entorno (en producción: https://tu-dominio/api). */
export const API_URL = new InjectionToken<string>('API_URL', {
  providedIn: 'root',
  factory: () => 'http://localhost:5080/api',
});
