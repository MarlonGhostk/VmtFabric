using System.Diagnostics;

namespace VmtFabricApi.Middlewares;

/// <summary>Asigna un Correlation-Id a cada petición, la registra y mide su duración.</summary>
public class LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault()
                            ?? Guid.NewGuid().ToString("N")[..8];
        context.Items["CorrelationId"] = correlationId;

        var reloj = Stopwatch.StartNew();

        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Correlation-Id"] = correlationId;
            context.Response.Headers["X-Tiempo-ms"] = reloj.ElapsedMilliseconds.ToString();
            return Task.CompletedTask;
        });

        logger.LogInformation("[{Id}] -> {Metodo} {Ruta}{Query}",
            correlationId, context.Request.Method, context.Request.Path, context.Request.QueryString);

        try
        {
            await next(context);
        }
        finally
        {
            reloj.Stop();
            var status = context.Response.StatusCode;
            var nivel = status >= 500 ? LogLevel.Error : status >= 400 ? LogLevel.Warning : LogLevel.Information;
            logger.Log(nivel, "[{Id}] <- {Status} en {Tiempo}ms", correlationId, status, reloj.ElapsedMilliseconds);

            if (reloj.ElapsedMilliseconds > 1000)
                logger.LogWarning("[{Id}] Petición LENTA", correlationId);
        }
    }
}
