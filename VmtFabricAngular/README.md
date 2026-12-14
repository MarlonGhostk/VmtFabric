# VmtFabric Angular

Aplicación Angular standalone para gestionar VmtFabric. La interfaz toma como base la maqueta de `PosibleImplementacion` y consume `VmtFabricApi`.

## Requisitos

- Node.js compatible con Angular CLI 22.
- SQL Server preparado con `VmtFabricApi/Database/VmtFabric_DDL.sql`.
- API iniciada desde `VmtFabricApi` con `dotnet run` (por defecto, `http://localhost:5080`).

## Ejecutar

Desde esta carpeta:

```bash
npm install
npm start
```

La aplicación queda en `http://localhost:4200`. La URL base de la API se define en `src/app/api/api.config.ts` como `http://localhost:5080/api`; el origen local está permitido por la configuración CORS de la API.

## Módulos

- Dashboard y análisis: indicadores calculados con colaboradores, clientes, asignaciones y evaluaciones de la API.
- Colaboradores, clientes, planes de carrera, hitos, evaluaciones, temas, usuarios y tecnologías: consulta y operaciones CRUD según los endpoints disponibles.
- Reportes: lectura de la bitácora de auditoría.
- Configuración: consulta de roles, permisos y cargos.

La aplicación necesita que la API y SQL Server estén disponibles. Si no puede conectarse, las páginas muestran el error recibido y permiten reintentar al recargar la vista.

## Verificación

```bash
npm run build
npm test -- --watch=false
```
