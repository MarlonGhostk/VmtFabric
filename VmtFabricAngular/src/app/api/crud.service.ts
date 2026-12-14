import { HttpClient, HttpParams } from '@angular/common/http';
import { inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from './api.config';

export type Filtros = Record<string, string | number | boolean | null | undefined>;

function aParams(filtros?: Filtros): HttpParams {
  let params = new HttpParams();
  for (const [clave, valor] of Object.entries(filtros ?? {})) {
    if (valor !== null && valor !== undefined && valor !== '') params = params.set(clave, String(valor));
  }
  return params;
}

/** CRUD para tablas con clave simple: api/<recurso>, api/<recurso>/{id}. */
export abstract class CrudService<TRespuesta, TSolicitud> {
  protected readonly http = inject(HttpClient);
  protected readonly baseUrl: string;

  protected constructor(recurso: string) {
    this.baseUrl = `${inject(API_URL)}/${recurso}`;
  }

  listar(filtros?: Filtros): Observable<TRespuesta[]> {
    return this.http.get<TRespuesta[]>(this.baseUrl, { params: aParams(filtros) });
  }

  obtener(id: number): Observable<TRespuesta> {
    return this.http.get<TRespuesta>(`${this.baseUrl}/${id}`);
  }

  crear(datos: TSolicitud): Observable<TRespuesta> {
    return this.http.post<TRespuesta>(this.baseUrl, datos);
  }

  actualizar(id: number, datos: TSolicitud): Observable<TRespuesta> {
    return this.http.put<TRespuesta>(`${this.baseUrl}/${id}`, datos);
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}

/** CRUD para tablas intermedias con clave compuesta: api/<recurso>/{a}/{b}. */
export abstract class RelacionService<TRespuesta, TSolicitud> {
  protected readonly http = inject(HttpClient);
  protected readonly baseUrl: string;

  protected constructor(recurso: string) {
    this.baseUrl = `${inject(API_URL)}/${recurso}`;
  }

  listar(filtros?: Filtros): Observable<TRespuesta[]> {
    return this.http.get<TRespuesta[]>(this.baseUrl, { params: aParams(filtros) });
  }

  obtener(a: number, b: number): Observable<TRespuesta> {
    return this.http.get<TRespuesta>(`${this.baseUrl}/${a}/${b}`);
  }

  crear(datos: TSolicitud): Observable<TRespuesta> {
    return this.http.post<TRespuesta>(this.baseUrl, datos);
  }

  actualizar(a: number, b: number, datos: TSolicitud): Observable<TRespuesta> {
    return this.http.put<TRespuesta>(`${this.baseUrl}/${a}/${b}`, datos);
  }

  eliminar(a: number, b: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${a}/${b}`);
  }
}
