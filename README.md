# VmtFabric

## VmtFabric API (.NET 10)

Web API ASP.NET Core 10 + Entity Framework Core 10 sobre la base de datos SQL Server **VmtFabric**, pensada para
ser consumida por una app Angular. El DDL (`VmtFabricApi/Database/VmtFabric_DDL.sql`) sigue siendo la fuente de
verdad del esquema: la API **no** hace migraciones.

## Estructura

```
VmtFabric/
├─ VmtFabric.slnx                 Solución (abre este archivo en Visual Studio)
├─ VmtFabricApi/
│  ├─ Controllers/                CrudController (base genérica) + un controlador por tabla
│  ├─ Data/                       VmtFabricDbContext
│  ├─ Models/                     Entidades (reflejan las tablas del DDL)
│  ├─ Dtos/                       Lo que Angular envía (con validaciones de los CHECK del DDL)
│  ├─ Exceptions/                 NoEncontrado / Conflicto / ReglaNegocio
│  ├─ Middlewares/                Logging (Correlation-Id) y manejo de errores (ProblemDetails)
│  ├─ Services/                   ClaveHasher (PBKDF2)
│  ├─ Database/                   VmtFabric_DDL.sql
│  ├─ Program.cs · appsettings.json · VmtFabricApi.http
└─ VmtFabricAngular/              Aplicación Angular 22 con componentes y conexión a la API
```

## Puesta en marcha

1. **Base de datos:** ejecuta `Database/VmtFabric_DDL.sql` en SQL Server (⚠ borra y recrea `VmtFabric`).
2. **Cadena de conexión:** edita `appsettings.json` → `ConnectionStrings:VmtFabric`.
   Ejemplos: `Server=localhost\SQLEXPRESS;...` · `Server=(localdb)\MSSQLLocalDB;...` · con usuario SQL:
   `Server=...;User Id=sa;Password=...;TrustServerCertificate=True`.
3. **Ejecutar:**
   ```bash
   cd VmtFabricApi
   dotnet run
   ```
4. Abre `http://localhost:5080/health` → debe responder `{"estado":"ok"}`.
5. Prueba los endpoints con `VmtFabricApi.http` (Visual Studio / VS Code con REST Client).
   El documento OpenAPI está en `http://localhost:5080/openapi/v1.json`.

## Endpoints

Cada tabla expone `GET api/<tabla>`, `GET api/<tabla>/{id}`, `POST`, `PUT api/<tabla>/{id}` y `DELETE api/<tabla>/{id}`.

| Recurso | Notas |
|---|---|
| `rol`, `permiso`, `cargo`, `cliente`, `tecnologia` | Catálogos |
| `colaborador` | Filtros: `?estado=`, `?liderDirectoId=` |
| `colaborador/resumen` | Solo lectura, vista `v_colaborador_resumen`. Filtros: `?estado=`, `?clienteId=` |
| `usuario` | La clave se guarda con hash PBKDF2 y **nunca** se devuelve. Obligatoria al crear |
| `documento_colaborador` | Guarda la ruta del archivo, no el binario. Filtros: `?colaboradorId=`, `?tipoDocumento=` |
| `asignacion` | Filtros: `?colaboradorId=`, `?clienteId=`, `?estado=` |
| `plan_carrera` / `plan_carrera_hito` | Cabecera / detalle. Hitos: `?planCarreraId=` |
| `evaluacion` / `evaluacion_tema` | Cabecera / detalle. Temas: `?evaluacionId=` |
| `rol_permiso`, `colaborador_tecnologia`, `asignacion_tecnologia` | Tablas intermedias: `GET/PUT/DELETE api/<tabla>/{a}/{b}` (`rol_permiso` no tiene PUT) |
| `auditoria_evento` | Solo lectura. Filtros: `?entidad=`, `?entidadId=`, `?usuarioId=`, `?take=` |
| `/health` | Comprueba la conexión a SQL Server |

## Comportamiento que conviene conocer

- **Borrado lógico:** `DELETE` marca `eliminado_en` en las tablas que lo tienen; las consultas ya ocultan esas filas.
  En tablas sin esa columna (hitos, temas, intermedias) el borrado es físico.
- **Errores uniformes (ProblemDetails):** 400 validación o regla de negocio, 404 no existe, 409 duplicado / clave foránea /
  solapamiento, 503 SQL Server inaccesible. Las reglas CHECK, los índices únicos y los `THROW` de los triggers del DDL
  se traducen a mensajes en español. Cada respuesta lleva `X-Correlation-Id`.
- **Fechas y estados:** `creado_en` / `actualizado_en` los gestiona la base de datos; el cliente no puede enviarlos.
  Los valores de estado/tipo se validan contra los mismos listados que los CHECK del DDL.
- **CORS:** orígenes permitidos en `appsettings.json` → `Cors:Origins` (por defecto `http://localhost:4200`).

## Angular

La aplicación Angular está en `VmtFabricAngular/`. Para ejecutarla:

```bash
cd VmtFabricAngular
npm install
npm start
```

La interfaz queda en `http://localhost:4200` y consume la API en `http://localhost:5080/api`.
Inicia primero SQL Server y `VmtFabricApi` siguiendo los pasos anteriores.

## Cambios respecto a la versión .NET 8

| Antes | Ahora |
|---|---|
| `net8.0`, EF Core 8, Swashbuckle | `net10.0`, EF Core 10, OpenAPI integrado (`AddOpenApi`) |
| Las entidades se recibían y devolvían directamente | DTOs de entrada con validación; la entidad nunca se expone |
| `GET usuario` devolvía `claveHash` | Nunca se devuelve; la clave se hashea al guardar |
| `FindAsync` (ignoraba el filtro de borrado lógico) | Consulta con filtro: un registro eliminado da 404 |
| `INSERT`/`UPDATE` con `OUTPUT` (falla con triggers, Msg 334) | `UseSqlOutputClause(false)` en todas las tablas |
| `creado_en` se enviaba como `0001-01-01` | Lo asigna la base de datos |
| Errores de SQL → 500 | Traducidos a 400 / 404 / 409 / 503 |
| `WeatherForecast`, 19 KB de mapeo columna por columna | Eliminado; convención `PascalCase → snake_case` |
