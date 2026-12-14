USE master;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ============================================================================
-- 1. CREACIÓN Y RECREACIÓN LIMPIA DE LA BASE DE DATOS
-- ============================================================================
IF DB_ID(N'VmtFabric') IS NOT NULL
BEGIN
    DECLARE @kill NVARCHAR(MAX) = N'';
    SELECT @kill += N'KILL ' + CAST(session_id AS NVARCHAR(10)) + N';'
    FROM sys.dm_exec_sessions
    WHERE database_id = DB_ID(N'VmtFabric')
      AND session_id <> @@SPID;

    IF LEN(@kill) > 0 EXEC sp_executesql @kill;

    ALTER DATABASE [VmtFabric] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [VmtFabric];
END;
GO

CREATE DATABASE [VmtFabric];
GO

USE [VmtFabric];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ============================================================================
-- 2. SECUENCIAS
-- ============================================================================
CREATE SEQUENCE dbo.seq_auditoria_evento
    AS BIGINT
    START WITH 1
    INCREMENT BY 1;
GO

-- ============================================================================
-- 3. TABLAS INDEPENDIENTES (MAESTRAS)
-- ============================================================================
CREATE TABLE dbo.rol (
    rol_id          INT           IDENTITY(1,1) NOT NULL,
    codigo          NVARCHAR(30)  NOT NULL,
    nombre          NVARCHAR(80)  NOT NULL,
    descripcion     NVARCHAR(250) NULL,
    creado_en       DATETIME2(3)  NOT NULL CONSTRAINT df_rol_creado_en DEFAULT SYSUTCDATETIME(),
    actualizado_en  DATETIME2(3)  NOT NULL CONSTRAINT df_rol_actualizado_en DEFAULT SYSUTCDATETIME(),
    eliminado_en    DATETIME2(3)  NULL
);
GO

CREATE TABLE dbo.permiso (
    permiso_id      INT           IDENTITY(1,1) NOT NULL,
    codigo          NVARCHAR(80)  NOT NULL,
    nombre          NVARCHAR(120) NOT NULL,
    modulo          NVARCHAR(60)  NOT NULL,
    creado_en       DATETIME2(3)  NOT NULL CONSTRAINT df_permiso_creado_en DEFAULT SYSUTCDATETIME(),
    actualizado_en  DATETIME2(3)  NOT NULL CONSTRAINT df_permiso_actualizado_en DEFAULT SYSUTCDATETIME(),
    eliminado_en    DATETIME2(3)  NULL
);
GO

CREATE TABLE dbo.cargo (
    cargo_id        INT           IDENTITY(1,1) NOT NULL,
    codigo          NVARCHAR(30)  NOT NULL,
    nombre          NVARCHAR(120) NOT NULL,
    descripcion     NVARCHAR(300) NULL,
    activo          BIT           NOT NULL CONSTRAINT df_cargo_activo DEFAULT (1),
    creado_en       DATETIME2(3)  NOT NULL CONSTRAINT df_cargo_creado_en DEFAULT SYSUTCDATETIME(),
    actualizado_en  DATETIME2(3)  NOT NULL CONSTRAINT df_cargo_actualizado_en DEFAULT SYSUTCDATETIME(),
    eliminado_en    DATETIME2(3)  NULL
);
GO

CREATE TABLE dbo.cliente (
    cliente_id             INT            IDENTITY(1,1) NOT NULL,
    codigo                 NVARCHAR(30)   NULL,
    nombre                 NVARCHAR(150)  NOT NULL,
    industria              NVARCHAR(100)  NULL,
    responsable            NVARCHAR(150)  NULL,
    correo                 NVARCHAR(180)  NOT NULL,
    telefono               NVARCHAR(30)   NULL,
    fecha_inicio_relacion  DATE           NULL,
    tarifa_mensual         DECIMAL(14,2)  NULL,
    estado                 NVARCHAR(20)   NOT NULL CONSTRAINT df_cliente_estado DEFAULT (N'ACTIVO'),
    notas                  NVARCHAR(1000) NULL,
    creado_en              DATETIME2(3)   NOT NULL CONSTRAINT df_cliente_creado_en DEFAULT SYSUTCDATETIME(),
    actualizado_en         DATETIME2(3)   NOT NULL CONSTRAINT df_cliente_actualizado_en DEFAULT SYSUTCDATETIME(),
    eliminado_en           DATETIME2(3)   NULL
);
GO

CREATE TABLE dbo.tecnologia (
    tecnologia_id   INT           IDENTITY(1,1) NOT NULL,
    nombre          NVARCHAR(100) NOT NULL,
    categoria       NVARCHAR(80)  NULL,
    activa          BIT           NOT NULL CONSTRAINT df_tecnologia_activa DEFAULT (1),
    creado_en       DATETIME2(3)  NOT NULL CONSTRAINT df_tecnologia_creado_en DEFAULT SYSUTCDATETIME(),
    actualizado_en  DATETIME2(3)  NOT NULL CONSTRAINT df_tecnologia_actualizado_en DEFAULT SYSUTCDATETIME(),
    eliminado_en    DATETIME2(3)  NULL
);
GO

-- ============================================================================
-- 4. TABLAS DEPENDIENTES (MAESTRAS DEPENDIENTES)
-- ============================================================================
CREATE TABLE dbo.colaborador (
    colaborador_id         INT            IDENTITY(1,1) NOT NULL,
    codigo_empleado        NVARCHAR(32)   NOT NULL,
    tipo_identificacion    NVARCHAR(20)   NOT NULL CONSTRAINT df_colaborador_tipo_id DEFAULT (N'CEDULA'),
    numero_identificacion  NVARCHAR(30)   NOT NULL,
    nombres                NVARCHAR(100)  NOT NULL,
    apellidos              NVARCHAR(100)  NOT NULL,
    correo_corporativo     NVARCHAR(180)  NOT NULL,
    correo_personal        NVARCHAR(180)  NULL,
    telefono               NVARCHAR(30)   NULL,
    estado                 NVARCHAR(20)   NOT NULL CONSTRAINT df_colaborador_estado DEFAULT (N'EN_BANCA'),
    fecha_ingreso          DATE           NULL,
    fecha_desvinculacion   DATE           NULL,
    lider_directo_id       INT            NULL,
    observaciones          NVARCHAR(1000) NULL,
    creado_en              DATETIME2(3)   NOT NULL CONSTRAINT df_colaborador_creado_en DEFAULT SYSUTCDATETIME(),
    actualizado_en         DATETIME2(3)   NOT NULL CONSTRAINT df_colaborador_actualizado_en DEFAULT SYSUTCDATETIME(),
    eliminado_en           DATETIME2(3)   NULL
);
GO

CREATE TABLE dbo.usuario (
    usuario_id        INT           IDENTITY(1,1) NOT NULL,
    rol_id            INT           NOT NULL,
    colaborador_id    INT           NULL,
    nombre_visible    NVARCHAR(120) NOT NULL,
    correo            NVARCHAR(180) NOT NULL,
    clave_hash        NVARCHAR(255) NULL,
    estado            NVARCHAR(20)  NOT NULL CONSTRAINT df_usuario_estado DEFAULT (N'ACTIVO'),
    ultimo_acceso_en  DATETIME2(3)  NULL,
    creado_en         DATETIME2(3)  NOT NULL CONSTRAINT df_usuario_creado_en DEFAULT SYSUTCDATETIME(),
    actualizado_en    DATETIME2(3)  NOT NULL CONSTRAINT df_usuario_actualizado_en DEFAULT SYSUTCDATETIME(),
    eliminado_en      DATETIME2(3)  NULL
);
GO

-- Almacena ruta/URL en lugar de VARBINARY para proteger el rendimiento
CREATE TABLE dbo.documento_colaborador (
    documento_colaborador_id INT           IDENTITY(1,1) NOT NULL,
    colaborador_id           INT           NOT NULL,
    cargado_por_usuario_id   INT           NULL,
    tipo_documento           NVARCHAR(30)  NOT NULL,
    nombre_archivo           NVARCHAR(200) NOT NULL,
    ruta_almacenamiento      NVARCHAR(500) NOT NULL,
    tipo_contenido           NVARCHAR(100) NULL,
    tamano_bytes             BIGINT        NULL,
    huella_sha256            CHAR(64)      NULL,
    creado_en                DATETIME2(3)  NOT NULL CONSTRAINT df_documento_creado_en DEFAULT SYSUTCDATETIME(),
    actualizado_en           DATETIME2(3)  NOT NULL CONSTRAINT df_documento_actualizado_en DEFAULT SYSUTCDATETIME(),
    eliminado_en             DATETIME2(3)  NULL
);
GO

-- ============================================================================
-- 5. TABLAS TRANSACCIONALES Y CABECERA - DETALLE
-- ============================================================================
-- Transaccional principal (Una asignación ACTIVA por colaborador)
CREATE TABLE dbo.asignacion (
    asignacion_id            INT           IDENTITY(1,1) NOT NULL,
    colaborador_id           INT           NOT NULL,
    cliente_id               INT           NOT NULL,
    cargo_id                 INT           NOT NULL,
    lider_asignacion_id      INT           NULL,
    asignado_por_usuario_id  INT           NULL,
    nivel_seniority          NVARCHAR(30)  NOT NULL,
    tarifa_mensual_asignada  DECIMAL(14,2) NULL,
    estado                   NVARCHAR(20)  NOT NULL CONSTRAINT df_asignacion_estado DEFAULT (N'ACTIVA'),
    fecha_ingreso            DATE          NOT NULL,
    fecha_salida             DATE          NULL,
    fecha_fin_contrato       DATE          NULL,
    funciones_inicio         NVARCHAR(MAX) NULL,
    funciones_actuales       NVARCHAR(MAX) NULL,
    calificacion             DECIMAL(5,2)  NULL,
    creado_en                DATETIME2(3)  NOT NULL CONSTRAINT df_asignacion_creado_en DEFAULT SYSUTCDATETIME(),
    actualizado_en           DATETIME2(3)  NOT NULL CONSTRAINT df_asignacion_actualizado_en DEFAULT SYSUTCDATETIME(),
    eliminado_en             DATETIME2(3)  NULL
);
GO

-- Cabecera: Plan de carrera
CREATE TABLE dbo.plan_carrera (
    plan_carrera_id       INT           IDENTITY(1,1) NOT NULL,
    colaborador_id        INT           NOT NULL,
    cargo_objetivo_id     INT           NULL,
    mentor_id             INT           NULL,
    modo_avance           NVARCHAR(20)  NOT NULL CONSTRAINT df_plan_carrera_modo_avance DEFAULT (N'MANUAL'),
    porcentaje_avance     DECIMAL(5,2)  NOT NULL CONSTRAINT df_plan_carrera_avance DEFAULT (0),
    proximo_objetivo      NVARCHAR(250) NOT NULL,
    url_plan_habilidades  NVARCHAR(500) NULL,
    fecha_asignacion      DATE          NOT NULL CONSTRAINT df_plan_carrera_fecha_asig DEFAULT (CAST(SYSUTCDATETIME() AS DATE)),
    fecha_objetivo        DATE          NULL,
    estado                NVARCHAR(20)  NOT NULL CONSTRAINT df_plan_carrera_estado DEFAULT (N'ACTIVO'),
    creado_en             DATETIME2(3)  NOT NULL CONSTRAINT df_plan_carrera_creado_en DEFAULT SYSUTCDATETIME(),
    actualizado_en        DATETIME2(3)  NOT NULL CONSTRAINT df_plan_carrera_actualizado_en DEFAULT SYSUTCDATETIME(),
    eliminado_en          DATETIME2(3)  NULL
);
GO

-- Detalle: Hito del plan de carrera
CREATE TABLE dbo.plan_carrera_hito (
    plan_carrera_hito_id  INT           IDENTITY(1,1) NOT NULL,
    plan_carrera_id       INT           NOT NULL,
    tipo_hito             NVARCHAR(30)  NOT NULL,
    titulo                NVARCHAR(180) NOT NULL,
    descripcion           NVARCHAR(500) NULL,
    fecha_objetivo        DATE          NULL,
    fecha_completado      DATE          NULL,
    porcentaje_avance     DECIMAL(5,2)  NOT NULL CONSTRAINT df_plan_hito_avance DEFAULT (0),
    estado                NVARCHAR(20)  NOT NULL CONSTRAINT df_plan_hito_estado DEFAULT (N'PENDIENTE'),
    orden                 SMALLINT      NOT NULL CONSTRAINT df_plan_hito_orden DEFAULT (1),
    creado_en             DATETIME2(3)  NOT NULL CONSTRAINT df_plan_hito_creado_en DEFAULT SYSUTCDATETIME(),
    actualizado_en        DATETIME2(3)  NOT NULL CONSTRAINT df_plan_hito_actualizado_en DEFAULT SYSUTCDATETIME()
);
GO

-- Cabecera: Evaluación técnica
CREATE TABLE dbo.evaluacion (
    evaluacion_id         INT            IDENTITY(1,1) NOT NULL,
    codigo_evaluacion     NVARCHAR(30)   NOT NULL,
    colaborador_id        INT            NOT NULL,
    evaluador_usuario_id  INT            NULL,
    nombre_evaluador      NVARCHAR(150)  NOT NULL,
    nombre_prueba         NVARCHAR(150)  NOT NULL,
    fecha_evaluacion      DATE           NOT NULL,
    duracion_minutos      SMALLINT       NOT NULL,
    calificacion          DECIMAL(5,2)   NOT NULL,
    observaciones         NVARCHAR(1000) NULL,
    creado_en             DATETIME2(3)   NOT NULL CONSTRAINT df_evaluacion_creado_en DEFAULT SYSUTCDATETIME(),
    actualizado_en        DATETIME2(3)   NOT NULL CONSTRAINT df_evaluacion_actualizado_en DEFAULT SYSUTCDATETIME(),
    eliminado_en          DATETIME2(3)   NULL
);
GO

-- Detalle: Tema evaluado
CREATE TABLE dbo.evaluacion_tema (
    evaluacion_tema_id    INT           IDENTITY(1,1) NOT NULL,
    evaluacion_id         INT           NOT NULL,
    tema                  NVARCHAR(150) NOT NULL,
    respuestas_correctas  SMALLINT      NOT NULL,
    total_preguntas       SMALLINT      NOT NULL,
    comentario            NVARCHAR(500) NULL,
    orden                 SMALLINT      NOT NULL CONSTRAINT df_evaluacion_tema_orden DEFAULT (1)
);
GO

-- Bitácora transaccional (append-only, numerada con SEQUENCE)
CREATE TABLE dbo.auditoria_evento (
    auditoria_evento_id    BIGINT        NOT NULL CONSTRAINT df_auditoria_evento_id DEFAULT (NEXT VALUE FOR dbo.seq_auditoria_evento),
    usuario_id             INT           NULL,
    entidad                NVARCHAR(80)  NOT NULL,
    entidad_id             BIGINT        NULL,
    accion                 NVARCHAR(20)  NOT NULL,
    datos_anteriores_json  NVARCHAR(MAX) NULL,
    datos_nuevos_json      NVARCHAR(MAX) NULL,
    motivo                 NVARCHAR(500) NULL,
    creado_en              DATETIME2(3)  NOT NULL CONSTRAINT df_auditoria_creado_en DEFAULT SYSUTCDATETIME()
);
GO

-- ============================================================================
-- 6. TABLAS INTERMEDIAS (RELACIONES M:M)
-- ============================================================================
CREATE TABLE dbo.rol_permiso (
    rol_id      INT          NOT NULL,
    permiso_id  INT          NOT NULL,
    creado_en   DATETIME2(3) NOT NULL CONSTRAINT df_rol_permiso_creado_en DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE dbo.colaborador_tecnologia (
    colaborador_id     INT          NOT NULL,
    tecnologia_id      INT          NOT NULL,
    nivel              TINYINT      NOT NULL,
    ultima_evaluacion  DATE         NULL,
    fuente             NVARCHAR(80) NULL,
    actualizado_en     DATETIME2(3) NOT NULL CONSTRAINT df_colab_tec_actualizado_en DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE dbo.asignacion_tecnologia (
    asignacion_id  INT          NOT NULL,
    tecnologia_id  INT          NOT NULL,
    orden          SMALLINT     NOT NULL CONSTRAINT df_asig_tec_orden DEFAULT (1),
    creado_en      DATETIME2(3) NOT NULL CONSTRAINT df_asig_tec_creado_en DEFAULT SYSUTCDATETIME()
);
GO

-- ============================================================================
-- 7. RESTRICCIONES: PRIMARY KEYS
-- ============================================================================
ALTER TABLE dbo.rol                    ADD CONSTRAINT pk_rol                    PRIMARY KEY CLUSTERED (rol_id);
ALTER TABLE dbo.permiso                ADD CONSTRAINT pk_permiso                PRIMARY KEY CLUSTERED (permiso_id);
ALTER TABLE dbo.cargo                  ADD CONSTRAINT pk_cargo                  PRIMARY KEY CLUSTERED (cargo_id);
ALTER TABLE dbo.cliente                ADD CONSTRAINT pk_cliente                PRIMARY KEY CLUSTERED (cliente_id);
ALTER TABLE dbo.tecnologia             ADD CONSTRAINT pk_tecnologia             PRIMARY KEY CLUSTERED (tecnologia_id);
ALTER TABLE dbo.colaborador            ADD CONSTRAINT pk_colaborador            PRIMARY KEY CLUSTERED (colaborador_id);
ALTER TABLE dbo.usuario                ADD CONSTRAINT pk_usuario                PRIMARY KEY CLUSTERED (usuario_id);
ALTER TABLE dbo.documento_colaborador  ADD CONSTRAINT pk_documento_colaborador  PRIMARY KEY CLUSTERED (documento_colaborador_id);
ALTER TABLE dbo.asignacion             ADD CONSTRAINT pk_asignacion             PRIMARY KEY CLUSTERED (asignacion_id);
ALTER TABLE dbo.plan_carrera           ADD CONSTRAINT pk_plan_carrera           PRIMARY KEY CLUSTERED (plan_carrera_id);
ALTER TABLE dbo.plan_carrera_hito      ADD CONSTRAINT pk_plan_carrera_hito      PRIMARY KEY CLUSTERED (plan_carrera_hito_id);
ALTER TABLE dbo.evaluacion             ADD CONSTRAINT pk_evaluacion             PRIMARY KEY CLUSTERED (evaluacion_id);
ALTER TABLE dbo.evaluacion_tema        ADD CONSTRAINT pk_evaluacion_tema        PRIMARY KEY CLUSTERED (evaluacion_tema_id);
ALTER TABLE dbo.auditoria_evento       ADD CONSTRAINT pk_auditoria_evento       PRIMARY KEY CLUSTERED (auditoria_evento_id);
ALTER TABLE dbo.rol_permiso            ADD CONSTRAINT pk_rol_permiso            PRIMARY KEY CLUSTERED (rol_id, permiso_id);
ALTER TABLE dbo.colaborador_tecnologia ADD CONSTRAINT pk_colaborador_tecnologia PRIMARY KEY CLUSTERED (colaborador_id, tecnologia_id);
ALTER TABLE dbo.asignacion_tecnologia  ADD CONSTRAINT pk_asignacion_tecnologia  PRIMARY KEY CLUSTERED (asignacion_id, tecnologia_id);
GO

-- ============================================================================
-- 8. RESTRICCIONES: CHECK CONSTRAINTS (DOMINIO Y CONSISTENCIA)
-- ============================================================================
ALTER TABLE dbo.cliente WITH CHECK ADD CONSTRAINT ck_cliente_estado CHECK (estado IN (N'ACTIVO', N'INACTIVO'));
ALTER TABLE dbo.cliente WITH CHECK ADD CONSTRAINT ck_cliente_tarifa CHECK (tarifa_mensual IS NULL OR tarifa_mensual >= 0);

ALTER TABLE dbo.colaborador WITH CHECK ADD CONSTRAINT ck_colaborador_tipo_id CHECK (tipo_identificacion IN (N'CEDULA', N'PASAPORTE', N'RUC'));
ALTER TABLE dbo.colaborador WITH CHECK ADD CONSTRAINT ck_colaborador_estado CHECK (estado IN (N'ACTIVO', N'ASIGNADO', N'EN_BANCA', N'DESVINCULADO'));
ALTER TABLE dbo.colaborador WITH CHECK ADD CONSTRAINT ck_colaborador_fechas CHECK (fecha_desvinculacion IS NULL OR fecha_ingreso IS NULL OR fecha_desvinculacion >= fecha_ingreso);
ALTER TABLE dbo.colaborador WITH CHECK ADD CONSTRAINT ck_colaborador_sin_autolider CHECK (lider_directo_id IS NULL OR lider_directo_id <> colaborador_id);

ALTER TABLE dbo.usuario WITH CHECK ADD CONSTRAINT ck_usuario_estado CHECK (estado IN (N'ACTIVO', N'INACTIVO'));

ALTER TABLE dbo.documento_colaborador WITH CHECK ADD CONSTRAINT ck_documento_tipo CHECK (tipo_documento IN (N'CV', N'CEDULA', N'CONTRATO', N'CERTIFICADO', N'OTRO'));
ALTER TABLE dbo.documento_colaborador WITH CHECK ADD CONSTRAINT ck_documento_tamano CHECK (tamano_bytes IS NULL OR tamano_bytes >= 0);
ALTER TABLE dbo.documento_colaborador WITH CHECK ADD CONSTRAINT ck_documento_sha256_hex CHECK (
    huella_sha256 IS NULL
    OR (LEN(huella_sha256) = 64 AND huella_sha256 NOT LIKE N'%[^0-9A-Fa-f]%')
);

ALTER TABLE dbo.asignacion WITH CHECK ADD CONSTRAINT ck_asignacion_nivel CHECK (nivel_seniority IN (N'Junior', N'Semi Senior', N'Senior', N'Lead'));
ALTER TABLE dbo.asignacion WITH CHECK ADD CONSTRAINT ck_asignacion_tarifa CHECK (tarifa_mensual_asignada IS NULL OR tarifa_mensual_asignada >= 0);
ALTER TABLE dbo.asignacion WITH CHECK ADD CONSTRAINT ck_asignacion_estado CHECK (estado IN (N'PLANIFICADA', N'ACTIVA', N'FINALIZADA', N'CANCELADA'));
ALTER TABLE dbo.asignacion WITH CHECK ADD CONSTRAINT ck_asignacion_salida_vs_estado CHECK (
    (estado IN (N'PLANIFICADA', N'ACTIVA') AND fecha_salida IS NULL)
    OR (estado = N'FINALIZADA' AND fecha_salida IS NOT NULL)
    OR (estado = N'CANCELADA')
);
ALTER TABLE dbo.asignacion WITH CHECK ADD CONSTRAINT ck_asignacion_fechas CHECK (fecha_salida IS NULL OR fecha_salida >= fecha_ingreso);
ALTER TABLE dbo.asignacion WITH CHECK ADD CONSTRAINT ck_asignacion_fin_contrato CHECK (fecha_fin_contrato IS NULL OR fecha_fin_contrato >= fecha_ingreso);
ALTER TABLE dbo.asignacion WITH CHECK ADD CONSTRAINT ck_asignacion_calificacion CHECK (calificacion IS NULL OR (calificacion >= 0 AND calificacion <= 100));

ALTER TABLE dbo.colaborador_tecnologia WITH CHECK ADD CONSTRAINT ck_colaborador_tecnologia_nivel CHECK (nivel BETWEEN 1 AND 5);

ALTER TABLE dbo.plan_carrera WITH CHECK ADD CONSTRAINT ck_plan_carrera_modo_avance CHECK (modo_avance IN (N'MANUAL', N'AUTOMATICO'));
ALTER TABLE dbo.plan_carrera WITH CHECK ADD CONSTRAINT ck_plan_carrera_avance CHECK (porcentaje_avance BETWEEN 0 AND 100);
ALTER TABLE dbo.plan_carrera WITH CHECK ADD CONSTRAINT ck_plan_carrera_estado CHECK (estado IN (N'ACTIVO', N'COMPLETADO', N'ARCHIVADO'));
ALTER TABLE dbo.plan_carrera WITH CHECK ADD CONSTRAINT ck_plan_carrera_fechas CHECK (fecha_objetivo IS NULL OR fecha_objetivo >= fecha_asignacion);

ALTER TABLE dbo.plan_carrera_hito WITH CHECK ADD CONSTRAINT ck_plan_hito_tipo CHECK (tipo_hito IN (N'OBJETIVO', N'CURSO', N'CERTIFICACION', N'PROMOCION', N'OTRO'));
ALTER TABLE dbo.plan_carrera_hito WITH CHECK ADD CONSTRAINT ck_plan_hito_estado CHECK (estado IN (N'PENDIENTE', N'EN_PROGRESO', N'COMPLETADO', N'CANCELADO'));
ALTER TABLE dbo.plan_carrera_hito WITH CHECK ADD CONSTRAINT ck_plan_hito_avance_estado CHECK (
    (estado = N'PENDIENTE' AND porcentaje_avance = 0)
    OR (estado = N'COMPLETADO' AND porcentaje_avance = 100)
    OR (estado IN (N'EN_PROGRESO', N'CANCELADO') AND porcentaje_avance BETWEEN 0 AND 100)
);
ALTER TABLE dbo.plan_carrera_hito WITH CHECK ADD CONSTRAINT ck_plan_hito_fecha_completado CHECK (
    (estado = N'COMPLETADO' AND fecha_completado IS NOT NULL)
    OR (estado IN (N'PENDIENTE', N'EN_PROGRESO') AND fecha_completado IS NULL)
    OR (estado = N'CANCELADO')
);

ALTER TABLE dbo.evaluacion WITH CHECK ADD CONSTRAINT ck_evaluacion_duracion CHECK (duracion_minutos > 0);
ALTER TABLE dbo.evaluacion WITH CHECK ADD CONSTRAINT ck_evaluacion_calificacion CHECK (calificacion BETWEEN 0 AND 100);

ALTER TABLE dbo.evaluacion_tema WITH CHECK ADD CONSTRAINT ck_evaluacion_tema_preguntas CHECK (
    total_preguntas > 0
    AND respuestas_correctas >= 0
    AND respuestas_correctas <= total_preguntas
);

ALTER TABLE dbo.auditoria_evento WITH CHECK ADD CONSTRAINT ck_auditoria_accion CHECK (accion IN (N'INSERTAR', N'ACTUALIZAR', N'ELIMINAR', N'INICIO_SESION', N'EXPORTAR'));
ALTER TABLE dbo.auditoria_evento WITH CHECK ADD CONSTRAINT ck_auditoria_json CHECK (
    (datos_anteriores_json IS NULL OR ISJSON(datos_anteriores_json) = 1)
    AND (datos_nuevos_json IS NULL OR ISJSON(datos_nuevos_json) = 1)
);
GO

-- ============================================================================
-- 9. INTEGRIDAD REFERENCIAL: FOREIGN KEYS
-- ============================================================================
-- Tablas dependientes
ALTER TABLE dbo.colaborador WITH CHECK
ADD CONSTRAINT fk_colaborador_lider_directo
FOREIGN KEY (lider_directo_id) REFERENCES dbo.colaborador (colaborador_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.usuario WITH CHECK
ADD CONSTRAINT fk_usuario_rol
FOREIGN KEY (rol_id) REFERENCES dbo.rol (rol_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.usuario WITH CHECK
ADD CONSTRAINT fk_usuario_colaborador
FOREIGN KEY (colaborador_id) REFERENCES dbo.colaborador (colaborador_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.documento_colaborador WITH CHECK
ADD CONSTRAINT fk_documento_colaborador
FOREIGN KEY (colaborador_id) REFERENCES dbo.colaborador (colaborador_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.documento_colaborador WITH CHECK
ADD CONSTRAINT fk_documento_cargado_por
FOREIGN KEY (cargado_por_usuario_id) REFERENCES dbo.usuario (usuario_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;
GO

-- Tablas intermedias M:M
ALTER TABLE dbo.rol_permiso WITH CHECK
ADD CONSTRAINT fk_rol_permiso_rol
FOREIGN KEY (rol_id) REFERENCES dbo.rol (rol_id)
ON UPDATE NO ACTION ON DELETE CASCADE;

ALTER TABLE dbo.rol_permiso WITH CHECK
ADD CONSTRAINT fk_rol_permiso_permiso
FOREIGN KEY (permiso_id) REFERENCES dbo.permiso (permiso_id)
ON UPDATE NO ACTION ON DELETE CASCADE;

ALTER TABLE dbo.colaborador_tecnologia WITH CHECK
ADD CONSTRAINT fk_colaborador_tecnologia_colaborador
FOREIGN KEY (colaborador_id) REFERENCES dbo.colaborador (colaborador_id)
ON UPDATE NO ACTION ON DELETE CASCADE;

ALTER TABLE dbo.colaborador_tecnologia WITH CHECK
ADD CONSTRAINT fk_colaborador_tecnologia_tecnologia
FOREIGN KEY (tecnologia_id) REFERENCES dbo.tecnologia (tecnologia_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.asignacion_tecnologia WITH CHECK
ADD CONSTRAINT fk_asignacion_tecnologia_asignacion
FOREIGN KEY (asignacion_id) REFERENCES dbo.asignacion (asignacion_id)
ON UPDATE NO ACTION ON DELETE CASCADE;

ALTER TABLE dbo.asignacion_tecnologia WITH CHECK
ADD CONSTRAINT fk_asignacion_tecnologia_tecnologia
FOREIGN KEY (tecnologia_id) REFERENCES dbo.tecnologia (tecnologia_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;
GO

-- Tablas transaccionales y cabecera-detalle
ALTER TABLE dbo.asignacion WITH CHECK
ADD CONSTRAINT fk_asignacion_colaborador
FOREIGN KEY (colaborador_id) REFERENCES dbo.colaborador (colaborador_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.asignacion WITH CHECK
ADD CONSTRAINT fk_asignacion_cliente
FOREIGN KEY (cliente_id) REFERENCES dbo.cliente (cliente_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.asignacion WITH CHECK
ADD CONSTRAINT fk_asignacion_cargo
FOREIGN KEY (cargo_id) REFERENCES dbo.cargo (cargo_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.asignacion WITH CHECK
ADD CONSTRAINT fk_asignacion_lider
FOREIGN KEY (lider_asignacion_id) REFERENCES dbo.colaborador (colaborador_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.asignacion WITH CHECK
ADD CONSTRAINT fk_asignacion_usuario_registro
FOREIGN KEY (asignado_por_usuario_id) REFERENCES dbo.usuario (usuario_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.plan_carrera WITH CHECK
ADD CONSTRAINT fk_plan_carrera_colaborador
FOREIGN KEY (colaborador_id) REFERENCES dbo.colaborador (colaborador_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.plan_carrera WITH CHECK
ADD CONSTRAINT fk_plan_carrera_cargo_objetivo
FOREIGN KEY (cargo_objetivo_id) REFERENCES dbo.cargo (cargo_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.plan_carrera WITH CHECK
ADD CONSTRAINT fk_plan_carrera_mentor
FOREIGN KEY (mentor_id) REFERENCES dbo.colaborador (colaborador_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.plan_carrera_hito WITH CHECK
ADD CONSTRAINT fk_plan_carrera_hito_plan
FOREIGN KEY (plan_carrera_id) REFERENCES dbo.plan_carrera (plan_carrera_id)
ON UPDATE NO ACTION ON DELETE CASCADE;

ALTER TABLE dbo.evaluacion WITH CHECK
ADD CONSTRAINT fk_evaluacion_colaborador
FOREIGN KEY (colaborador_id) REFERENCES dbo.colaborador (colaborador_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.evaluacion WITH CHECK
ADD CONSTRAINT fk_evaluacion_evaluador_usuario
FOREIGN KEY (evaluador_usuario_id) REFERENCES dbo.usuario (usuario_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;

ALTER TABLE dbo.evaluacion_tema WITH CHECK
ADD CONSTRAINT fk_evaluacion_tema_evaluacion
FOREIGN KEY (evaluacion_id) REFERENCES dbo.evaluacion (evaluacion_id)
ON UPDATE NO ACTION ON DELETE CASCADE;

ALTER TABLE dbo.auditoria_evento WITH CHECK
ADD CONSTRAINT fk_auditoria_evento_usuario
FOREIGN KEY (usuario_id) REFERENCES dbo.usuario (usuario_id)
ON UPDATE NO ACTION ON DELETE NO ACTION;
GO

-- ============================================================================
-- 10. ÍNDICES ÚNICOS FILTRADOS E ÍNDICES DE CONSULTA
-- ============================================================================
CREATE UNIQUE NONCLUSTERED INDEX ux_rol_codigo
    ON dbo.rol (codigo) WHERE eliminado_en IS NULL;

CREATE UNIQUE NONCLUSTERED INDEX ux_permiso_codigo
    ON dbo.permiso (codigo) WHERE eliminado_en IS NULL;

CREATE UNIQUE NONCLUSTERED INDEX ux_usuario_correo
    ON dbo.usuario (correo) WHERE eliminado_en IS NULL;

CREATE UNIQUE NONCLUSTERED INDEX ux_usuario_colaborador_no_eliminado
    ON dbo.usuario (colaborador_id) WHERE colaborador_id IS NOT NULL AND eliminado_en IS NULL;

CREATE UNIQUE NONCLUSTERED INDEX ux_cargo_codigo
    ON dbo.cargo (codigo) WHERE eliminado_en IS NULL;

CREATE UNIQUE NONCLUSTERED INDEX ux_cargo_nombre
    ON dbo.cargo (nombre) WHERE eliminado_en IS NULL;

CREATE UNIQUE NONCLUSTERED INDEX ux_colaborador_codigo
    ON dbo.colaborador (codigo_empleado) WHERE eliminado_en IS NULL;

CREATE UNIQUE NONCLUSTERED INDEX ux_colaborador_identificacion
    ON dbo.colaborador (tipo_identificacion, numero_identificacion) WHERE eliminado_en IS NULL;

CREATE UNIQUE NONCLUSTERED INDEX ux_colaborador_correo
    ON dbo.colaborador (correo_corporativo) WHERE eliminado_en IS NULL;

CREATE UNIQUE NONCLUSTERED INDEX ux_cliente_codigo
    ON dbo.cliente (codigo) WHERE codigo IS NOT NULL AND eliminado_en IS NULL;

CREATE UNIQUE NONCLUSTERED INDEX ux_cliente_nombre
    ON dbo.cliente (nombre) WHERE eliminado_en IS NULL;

CREATE UNIQUE NONCLUSTERED INDEX ux_tecnologia_nombre
    ON dbo.tecnologia (nombre) WHERE eliminado_en IS NULL;

CREATE UNIQUE NONCLUSTERED INDEX ux_evaluacion_codigo
    ON dbo.evaluacion (codigo_evaluacion) WHERE eliminado_en IS NULL;

-- Unicidad operativa
CREATE UNIQUE NONCLUSTERED INDEX ux_asignacion_activa_colaborador
    ON dbo.asignacion (colaborador_id)
    WHERE estado = N'ACTIVA' AND eliminado_en IS NULL;

CREATE UNIQUE NONCLUSTERED INDEX ux_plan_carrera_colaborador_activo
    ON dbo.plan_carrera (colaborador_id)
    WHERE estado = N'ACTIVO' AND eliminado_en IS NULL;
GO

-- Índices para acelerar búsquedas frecuentes y consultas por fechas
CREATE NONCLUSTERED INDEX ix_usuario_rol_estado              ON dbo.usuario (rol_id, estado) WHERE eliminado_en IS NULL;
CREATE NONCLUSTERED INDEX ix_colaborador_estado              ON dbo.colaborador (estado) WHERE eliminado_en IS NULL;
CREATE NONCLUSTERED INDEX ix_colaborador_lider_estado        ON dbo.colaborador (lider_directo_id, estado) WHERE eliminado_en IS NULL;
CREATE NONCLUSTERED INDEX ix_documento_colaborador_tipo      ON dbo.documento_colaborador (colaborador_id, tipo_documento) WHERE eliminado_en IS NULL;
CREATE NONCLUSTERED INDEX ix_cliente_estado                  ON dbo.cliente (estado) WHERE eliminado_en IS NULL;
CREATE NONCLUSTERED INDEX ix_asignacion_colaborador_estado   ON dbo.asignacion (colaborador_id, estado) WHERE eliminado_en IS NULL;
CREATE NONCLUSTERED INDEX ix_asignacion_cliente_estado       ON dbo.asignacion (cliente_id, estado) WHERE eliminado_en IS NULL;
CREATE NONCLUSTERED INDEX ix_asignacion_fechas               ON dbo.asignacion (fecha_ingreso, fecha_salida) WHERE eliminado_en IS NULL;
CREATE NONCLUSTERED INDEX ix_asignacion_fin_contrato         ON dbo.asignacion (fecha_fin_contrato) WHERE estado = N'ACTIVA' AND eliminado_en IS NULL;
CREATE NONCLUSTERED INDEX ix_colaborador_tecnologia_nivel    ON dbo.colaborador_tecnologia (tecnologia_id, nivel);
CREATE NONCLUSTERED INDEX ix_plan_carrera_colab_estado       ON dbo.plan_carrera (colaborador_id, estado) WHERE eliminado_en IS NULL;
CREATE NONCLUSTERED INDEX ix_plan_carrera_hito_orden         ON dbo.plan_carrera_hito (plan_carrera_id, orden);
CREATE NONCLUSTERED INDEX ix_evaluacion_colaborador_fecha    ON dbo.evaluacion (colaborador_id, fecha_evaluacion DESC) WHERE eliminado_en IS NULL;
CREATE NONCLUSTERED INDEX ix_evaluacion_tema_orden           ON dbo.evaluacion_tema (evaluacion_id, orden);
CREATE NONCLUSTERED INDEX ix_auditoria_entidad_fecha         ON dbo.auditoria_evento (entidad, entidad_id, creado_en DESC);
CREATE NONCLUSTERED INDEX ix_auditoria_usuario_fecha         ON dbo.auditoria_evento (usuario_id, creado_en DESC);
GO

-- ============================================================================
-- 11. TRIGGERS DE AUDITORÍA, INTEGRIDAD Y REGLAS DE NEGOCIO
-- ============================================================================
-- 11.1 Triggers actualizado_en para tablas con PK
DECLARE @tabla sysname, @pk_col sysname, @sql NVARCHAR(MAX);
DECLARE cur_tablas CURSOR LOCAL FAST_FORWARD FOR
SELECT t.name, c2.name
FROM sys.tables t
INNER JOIN sys.columns c1 ON c1.object_id = t.object_id AND c1.name = N'actualizado_en'
INNER JOIN sys.columns c2 ON c2.object_id = t.object_id AND c2.name = t.name + N'_id'
WHERE t.schema_id = SCHEMA_ID(N'dbo');

OPEN cur_tablas;
FETCH NEXT FROM cur_tablas INTO @tabla, @pk_col;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @sql = N'
    CREATE OR ALTER TRIGGER dbo.tr_' + @tabla + N'_actualizado_en
    ON dbo.' + QUOTENAME(@tabla) + N'
    AFTER UPDATE
    AS
    BEGIN
        SET NOCOUNT ON;
        IF TRIGGER_NESTLEVEL() > 1 RETURN;

        UPDATE destino
        SET actualizado_en = SYSUTCDATETIME()
        FROM dbo.' + QUOTENAME(@tabla) + N' destino
        INNER JOIN inserted i ON i.' + QUOTENAME(@pk_col) + N' = destino.' + QUOTENAME(@pk_col) + N';
    END;';
    EXEC sp_executesql @sql;
    FETCH NEXT FROM cur_tablas INTO @tabla, @pk_col;
END;

CLOSE cur_tablas;
DEALLOCATE cur_tablas;
GO

-- 11.2 Trigger actualizado_en para PK compuesta (colaborador_tecnologia)
CREATE OR ALTER TRIGGER dbo.tr_colaborador_tecnologia_actualizado_en
ON dbo.colaborador_tecnologia
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL() > 1 RETURN;

    UPDATE ct
    SET actualizado_en = SYSUTCDATETIME()
    FROM dbo.colaborador_tecnologia ct
    INNER JOIN inserted i
        ON i.colaborador_id = ct.colaborador_id
       AND i.tecnologia_id  = ct.tecnologia_id;
END;
GO

-- 11.3 Integridad operativa de asignaciones y prevención de solapamiento
CREATE OR ALTER TRIGGER dbo.tr_asignacion_integridad
ON dbo.asignacion
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(OBJECT_ID(N'dbo.tr_asignacion_actualizado_en')) > 0 RETURN;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN dbo.colaborador c ON c.colaborador_id = i.colaborador_id
        WHERE i.eliminado_en IS NULL
          AND i.estado IN (N'PLANIFICADA', N'ACTIVA')
          AND (c.eliminado_en IS NOT NULL OR c.estado = N'DESVINCULADO')
    )
    BEGIN
        ;THROW 50010, N'No se puede asignar un colaborador eliminado o desvinculado.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN dbo.cliente cl ON cl.cliente_id = i.cliente_id
        WHERE i.eliminado_en IS NULL
          AND i.estado IN (N'PLANIFICADA', N'ACTIVA')
          AND (cl.eliminado_en IS NOT NULL OR cl.estado <> N'ACTIVO')
    )
    BEGIN
        ;THROW 50011, N'No se puede asignar a un cliente eliminado o inactivo.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN dbo.cargo cg ON cg.cargo_id = i.cargo_id
        WHERE i.eliminado_en IS NULL
          AND i.estado IN (N'PLANIFICADA', N'ACTIVA')
          AND (cg.eliminado_en IS NOT NULL OR cg.activo = 0)
    )
    BEGIN
        ;THROW 50013, N'No se puede asignar un cargo eliminado o inactivo.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN dbo.colaborador l ON l.colaborador_id = i.lider_asignacion_id
        WHERE i.eliminado_en IS NULL
          AND i.estado IN (N'PLANIFICADA', N'ACTIVA')
          AND l.eliminado_en IS NOT NULL
    )
    BEGIN
        ;THROW 50014, N'El líder de asignación seleccionado está eliminado lógicamente.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN dbo.asignacion a WITH (UPDLOCK, HOLDLOCK)
            ON a.colaborador_id = i.colaborador_id
           AND a.asignacion_id <> i.asignacion_id
           AND a.eliminado_en IS NULL
           AND a.estado IN (N'ACTIVA', N'FINALIZADA')
        WHERE i.eliminado_en IS NULL
          AND i.estado IN (N'ACTIVA', N'FINALIZADA')
          AND i.fecha_ingreso <= ISNULL(a.fecha_salida, '9999-12-31')
          AND ISNULL(i.fecha_salida, '9999-12-31') >= a.fecha_ingreso
    )
    BEGIN
        ;THROW 50012, N'El colaborador ya tiene una asignación con fechas efectivas solapadas.', 1;
    END;
END;
GO

-- 11.4 Recálculo automático de avance en cabecera plan_carrera desde detalle hitos
CREATE OR ALTER TRIGGER dbo.tr_plan_carrera_hito_recalcular_avance
ON dbo.plan_carrera_hito
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH planes_afectados AS (
        SELECT plan_carrera_id FROM inserted
        UNION
        SELECT plan_carrera_id FROM deleted
    ),
    resumen_hitos AS (
        SELECT
            pa.plan_carrera_id,
            COUNT(h.plan_carrera_hito_id) AS total_hitos_activos,
            CAST(AVG(h.porcentaje_avance) AS DECIMAL(5,2)) AS promedio_avance
        FROM planes_afectados pa
        LEFT JOIN dbo.plan_carrera_hito h
            ON h.plan_carrera_id = pa.plan_carrera_id
           AND h.estado <> N'CANCELADO'
        GROUP BY pa.plan_carrera_id
    )
    UPDATE pc
    SET pc.porcentaje_avance = CASE
            WHEN rh.total_hitos_activos > 0 THEN rh.promedio_avance
            ELSE 0.00
        END,
        pc.modo_avance = CASE
            WHEN rh.total_hitos_activos > 0 THEN N'AUTOMATICO'
            ELSE pc.modo_avance
        END,
        pc.actualizado_en = SYSUTCDATETIME()
    FROM dbo.plan_carrera pc
    INNER JOIN resumen_hitos rh ON rh.plan_carrera_id = pc.plan_carrera_id
    WHERE pc.eliminado_en IS NULL
      AND (rh.total_hitos_activos > 0 OR pc.modo_avance = N'AUTOMATICO');
END;
GO

-- 11.5 Auditoría automática al registrar colaboradores
CREATE OR ALTER TRIGGER dbo.tr_colaborador_auditoria_insert
ON dbo.colaborador
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.auditoria_evento (
        usuario_id,
        entidad,
        entidad_id,
        accion,
        datos_nuevos_json,
        motivo
    )
    SELECT
        NULL,
        N'colaborador',
        CAST(i.colaborador_id AS BIGINT),
        N'INSERTAR',
        (
            SELECT
                i.codigo_empleado,
                i.nombres,
                i.apellidos,
                i.correo_corporativo,
                i.estado
            FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        ),
        N'Alta automática registrada por trigger (SUSER: ' + SUSER_SNAME() + N')'
    FROM inserted AS i;
END;
GO

-- 11.6 Prevención de modificación o eliminación en auditoria_evento (append-only)
CREATE OR ALTER TRIGGER dbo.tr_auditoria_evento_solo_insercion
ON dbo.auditoria_evento
INSTEAD OF UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    THROW 50020, N'La tabla auditoria_evento es de solo inserción (append-only).', 1;
END;
GO

-- ============================================================================
-- 12. FUNCIONES DEFINIDAS POR EL USUARIO
-- ============================================================================
CREATE OR ALTER FUNCTION dbo.fn_promedio_calificacion_colaborador (
    @colaborador_id INT,
    @fecha_ini      DATE,
    @fecha_fin      DATE
)
RETURNS DECIMAL(5,2)
AS
BEGIN
    DECLARE @promedio DECIMAL(5,2);

    SELECT @promedio = CAST(AVG(calificacion) AS DECIMAL(5,2))
    FROM dbo.evaluacion
    WHERE colaborador_id = @colaborador_id
      AND eliminado_en IS NULL
      AND fecha_evaluacion BETWEEN @fecha_ini AND @fecha_fin;

    RETURN ISNULL(@promedio, 0.00);
END;
GO

-- ============================================================================
-- 13. PROCEDIMIENTOS ALMACENADOS (ENTRADA, FECHAS Y SALIDA OUTPUT)
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_registrar_auditoria
    @usuario_id             INT           = NULL,
    @entidad                NVARCHAR(80),
    @entidad_id             BIGINT        = NULL,
    @accion                 NVARCHAR(20),
    @datos_anteriores_json  NVARCHAR(MAX) = NULL,
    @datos_nuevos_json      NVARCHAR(MAX) = NULL,
    @motivo                 NVARCHAR(500) = NULL,
    @auditoria_evento_id    BIGINT        = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @nuevo_id BIGINT = NEXT VALUE FOR dbo.seq_auditoria_evento;

    INSERT INTO dbo.auditoria_evento (
        auditoria_evento_id, usuario_id, entidad, entidad_id, accion,
        datos_anteriores_json, datos_nuevos_json, motivo
    )
    VALUES (
        @nuevo_id, @usuario_id, @entidad, @entidad_id, @accion,
        @datos_anteriores_json, @datos_nuevos_json, @motivo
    );

    SET @auditoria_evento_id = @nuevo_id;
END;
GO

-- Procedimiento con manejo de fechas y filtro opcional de cliente
CREATE OR ALTER PROCEDURE dbo.sp_consultar_asignaciones_por_fechas
    @fecha_ini  DATE,
    @fecha_fin  DATE,
    @cliente_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        cl.nombre                                    AS cliente,
        c.codigo_empleado,
        CONCAT(c.nombres, N' ', c.apellidos)         AS colaborador,
        cg.nombre                                    AS cargo,
        a.nivel_seniority,
        a.estado,
        a.fecha_ingreso,
        a.fecha_salida,
        a.tarifa_mensual_asignada,
        a.calificacion
    FROM dbo.asignacion AS a
    INNER JOIN dbo.colaborador AS c  ON c.colaborador_id = a.colaborador_id
    INNER JOIN dbo.cliente     AS cl ON cl.cliente_id    = a.cliente_id
    INNER JOIN dbo.cargo       AS cg ON cg.cargo_id      = a.cargo_id
    WHERE a.eliminado_en IS NULL
      AND a.fecha_ingreso BETWEEN @fecha_ini AND @fecha_fin
      AND (@cliente_id IS NULL OR a.cliente_id = @cliente_id)
    ORDER BY cl.nombre, a.fecha_ingreso DESC;
END;
GO

-- Procedimiento con parámetros de entrada y parámetro de salida (OUTPUT)
CREATE OR ALTER PROCEDURE dbo.sp_promedio_evaluacion_colaborador
    @colaborador_id INT,
    @fecha_ini      DATE,
    @fecha_fin      DATE,
    @promedio       DECIMAL(5,2) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT @promedio = dbo.fn_promedio_calificacion_colaborador(@colaborador_id, @fecha_ini, @fecha_fin);
END;
GO

-- ============================================================================
-- 14. VISTAS OPERATIVAS Y DE AUTORIZACIÓN
-- ============================================================================
CREATE OR ALTER VIEW dbo.v_colaborador_resumen
AS
SELECT
    c.colaborador_id,
    c.codigo_empleado,
    CONCAT(c.nombres, N' ', c.apellidos)           AS nombre_completo,
    c.tipo_identificacion,
    c.numero_identificacion,
    c.correo_corporativo,
    c.estado,
    a.asignacion_id                                AS asignacion_activa_id,
    cl.cliente_id                                  AS cliente_actual_id,
    cl.nombre                                      AS cliente_actual,
    cg.cargo_id                                    AS cargo_actual_id,
    cg.nombre                                      AS cargo_actual,
    a.nivel_seniority                              AS nivel_actual,
    a.fecha_ingreso                                AS fecha_inicio_asignacion,
    a.fecha_fin_contrato,
    CASE
        WHEN a.fecha_fin_contrato IS NOT NULL
        THEN DATEDIFF(DAY, CAST(SYSUTCDATETIME() AS DATE), a.fecha_fin_contrato)
        ELSE NULL
    END                                            AS dias_para_vencer,
    pc.plan_carrera_id                             AS plan_carrera_activo_id,
    pc.modo_avance                                 AS modo_avance_plan_carrera,
    pc.porcentaje_avance                           AS avance_plan_carrera,
    pc.proximo_objetivo
FROM dbo.colaborador AS c
LEFT JOIN dbo.asignacion AS a
    ON a.colaborador_id = c.colaborador_id
   AND a.estado = N'ACTIVA'
   AND a.eliminado_en IS NULL
LEFT JOIN dbo.cliente AS cl
    ON cl.cliente_id = a.cliente_id
   AND cl.eliminado_en IS NULL
LEFT JOIN dbo.cargo AS cg
    ON cg.cargo_id = a.cargo_id
   AND cg.eliminado_en IS NULL
LEFT JOIN dbo.plan_carrera AS pc
    ON pc.colaborador_id = c.colaborador_id
   AND pc.estado = N'ACTIVO'
   AND pc.eliminado_en IS NULL
WHERE c.eliminado_en IS NULL;
GO

CREATE OR ALTER VIEW dbo.v_usuario_permiso_activo
AS
SELECT
    u.usuario_id,
    u.nombre_visible,
    u.correo,
    u.colaborador_id,
    r.rol_id,
    r.codigo          AS rol_codigo,
    r.nombre          AS rol_nombre,
    p.permiso_id,
    p.codigo          AS permiso_codigo,
    p.modulo          AS permiso_modulo
FROM dbo.usuario AS u
INNER JOIN dbo.rol AS r
    ON r.rol_id = u.rol_id
   AND r.eliminado_en IS NULL
INNER JOIN dbo.rol_permiso AS rp
    ON rp.rol_id = r.rol_id
INNER JOIN dbo.permiso AS p
    ON p.permiso_id = rp.permiso_id
   AND p.eliminado_en IS NULL
WHERE u.eliminado_en IS NULL
  AND u.estado = N'ACTIVO';
GO

-- ============================================================================
-- 15. SEGURIDAD Y CONTROL DE DATOS - DCL
-- ============================================================================
IF DATABASE_PRINCIPAL_ID(N'rol_app_vmtfabric') IS NULL
BEGIN
    CREATE ROLE rol_app_vmtfabric;
END;
GO

GRANT SELECT  ON dbo.auditoria_evento                     TO rol_app_vmtfabric;
GRANT SELECT  ON dbo.v_colaborador_resumen                TO rol_app_vmtfabric;
GRANT SELECT  ON dbo.v_usuario_permiso_activo             TO rol_app_vmtfabric;
GRANT EXECUTE ON dbo.sp_registrar_auditoria               TO rol_app_vmtfabric;
GRANT EXECUTE ON dbo.sp_consultar_asignaciones_por_fechas TO rol_app_vmtfabric;
GRANT EXECUTE ON dbo.sp_promedio_evaluacion_colaborador   TO rol_app_vmtfabric;
GRANT EXECUTE ON dbo.fn_promedio_calificacion_colaborador TO rol_app_vmtfabric;
DENY UPDATE, DELETE, ALTER ON dbo.auditoria_evento        TO rol_app_vmtfabric;
GO

PRINT N'Base de datos VmtFabric creada correctamente.';
GO