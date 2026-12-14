using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using VmtFabricApi.Exceptions;

namespace VmtFabricApi.Middlewares;

/// <summary>
/// Convierte cualquier excepción en una respuesta ProblemDetails (RFC 9457).
/// Además traduce los errores de SQL Server (duplicados, claves foráneas, CHECK y los THROW
/// de los triggers del DDL) a códigos HTTP útiles para Angular.
/// </summary>
public class ErrorHandlingMiddleware(ILogger<ErrorHandlingMiddleware> logger, IHostEnvironment env) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted) throw;

            var (status, titulo, detalle) = Clasificar(ex);

            if (status >= 500)
                logger.LogError(ex, "Error no controlado en {Ruta}", context.Request.Path);
            else
                logger.LogWarning("Error {Status} en {Ruta}: {Mensaje}", status, context.Request.Path, detalle);

            var problema = new ProblemDetails
            {
                Title = titulo,
                Status = status,
                Detail = status < 500 || env.IsDevelopment() ? detalle : "Ocurrió un error inesperado.",
                Instance = context.Request.Path
            };
            problema.Extensions["correlationId"] = context.Items["CorrelationId"];

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(problema, options: null, contentType: "application/problem+json");
        }
    }

    // Mensajes en español para las restricciones del DDL (CHECK y UNIQUE) que el usuario puede provocar.
    private static readonly Dictionary<string, string> MensajesRestriccion = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ck_asignacion_salida_vs_estado"] = "Una asignación PLANIFICADA o ACTIVA no puede tener fecha de salida, y una FINALIZADA la necesita.",
        ["ck_asignacion_fechas"] = "La fecha de salida no puede ser anterior a la fecha de ingreso.",
        ["ck_asignacion_fin_contrato"] = "La fecha de fin de contrato no puede ser anterior a la fecha de ingreso.",
        ["ck_colaborador_fechas"] = "La fecha de desvinculación no puede ser anterior a la fecha de ingreso.",
        ["ck_colaborador_sin_autolider"] = "Un colaborador no puede ser su propio líder directo.",
        ["ck_plan_carrera_fechas"] = "La fecha objetivo no puede ser anterior a la fecha de asignación del plan.",
        ["ck_plan_hito_avance_estado"] = "El avance del hito no coincide con su estado (PENDIENTE = 0 %, COMPLETADO = 100 %).",
        ["ck_plan_hito_fecha_completado"] = "Un hito COMPLETADO necesita fecha de completado; uno PENDIENTE o EN_PROGRESO no puede tenerla.",
        ["ck_evaluacion_tema_preguntas"] = "Las respuestas correctas no pueden superar el total de preguntas (y el total debe ser mayor que 0).",
        ["ux_asignacion_activa_colaborador"] = "El colaborador ya tiene una asignación ACTIVA.",
        ["ux_plan_carrera_colaborador_activo"] = "El colaborador ya tiene un plan de carrera ACTIVO.",
        ["ux_colaborador_codigo"] = "Ya existe un colaborador con ese código de empleado.",
        ["ux_colaborador_identificacion"] = "Ya existe un colaborador con ese tipo y número de identificación.",
        ["ux_colaborador_correo"] = "Ya existe un colaborador con ese correo corporativo.",
        ["ux_usuario_correo"] = "Ya existe un usuario con ese correo.",
        ["ux_usuario_colaborador_no_eliminado"] = "Ese colaborador ya tiene un usuario asociado.",
        ["ux_cliente_nombre"] = "Ya existe un cliente con ese nombre.",
        ["ux_cliente_codigo"] = "Ya existe un cliente con ese código.",
        ["ux_cargo_codigo"] = "Ya existe un cargo con ese código.",
        ["ux_cargo_nombre"] = "Ya existe un cargo con ese nombre.",
        ["ux_rol_codigo"] = "Ya existe un rol con ese código.",
        ["ux_permiso_codigo"] = "Ya existe un permiso con ese código.",
        ["ux_tecnologia_nombre"] = "Ya existe una tecnología con ese nombre.",
        ["ux_evaluacion_codigo"] = "Ya existe una evaluación con ese código.",
    };

    private static string Explicar(string? restriccion, string porDefecto) =>
        restriccion is not null && MensajesRestriccion.TryGetValue(restriccion, out var texto) ? texto : porDefecto;

    private static (int Status, string Titulo, string Detalle) Clasificar(Exception ex)
    {
        switch (ex)
        {
            case ReglaNegocioException:
                return (StatusCodes.Status400BadRequest, "Regla de negocio no cumplida", ex.Message);
            case NoEncontradoException:
                return (StatusCodes.Status404NotFound, "Recurso no encontrado", ex.Message);
            case ConflictoException:
                return (StatusCodes.Status409Conflict, "Conflicto con el estado actual del recurso", ex.Message);
        }

        var sql = BuscarSqlException(ex);
        if (sql is not null)
        {
            switch (sql.Number)
            {
                // Índices únicos filtrados (ux_*) y claves primarias.
                case 2601 or 2627:
                    return (409, "Valor duplicado",
                        Explicar(Nombre(sql.Message, "ux_", "pk_"), "Ya existe un registro con ese valor único (o la relación ya estaba registrada)."));

                // 547: FOREIGN KEY o CHECK.
                case 547:
                    if (Nombre(sql.Message, "fk_") is { } fk)
                        return (409, "Referencia inválida o registro en uso",
                            $"No se pudo completar la operación por la relación {fk}: el registro relacionado no existe o todavía está en uso.");
                    return (400, "Dato fuera de las reglas de la base de datos",
                        Explicar(Nombre(sql.Message, "ck_"), $"El dato incumple la regla {Nombre(sql.Message, "ck_") ?? "de integridad de la base de datos"}."));

                // THROW de los triggers del DDL (tr_asignacion_integridad, tr_auditoria_evento_solo_insercion).
                case 50010 or 50011 or 50013 or 50014 or 50020:
                    return (400, "Regla de negocio no cumplida", sql.Message);
                case 50012:
                    return (409, "Conflicto con el estado actual del recurso", sql.Message);

                case 1205:
                    return (409, "Conflicto de concurrencia", "La operación chocó con otra en curso. Inténtalo de nuevo.");

                // Servidor inaccesible, login fallido, base de datos inexistente, timeouts de red.
                case -2 or -1 or 2 or 53 or 233 or 4060 or 18456 or 10053 or 10054 or 10060:
                    return (503, "Base de datos no disponible", sql.Message);
            }
        }

        return (500, "Error interno del servidor", ex.Message);
    }

    private static SqlException? BuscarSqlException(Exception? ex)
    {
        for (; ex is not null; ex = ex.InnerException)
            if (ex is SqlException sql) return sql;
        return null;
    }

    /// <summary>Extrae de un mensaje de SQL Server el nombre de la restricción (p. ej. fk_asignacion_cliente).</summary>
    private static string? Nombre(string mensaje, params string[] prefijos)
    {
        var patron = $@"\b((?:{string.Join("|", prefijos)})\w+)\b";
        var m = Regex.Match(mensaje, patron, RegexOptions.IgnoreCase);
        return m.Success ? m.Groups[1].Value : null;
    }
}
