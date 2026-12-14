using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using VmtFabricApi.Data;
using VmtFabricApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Controladores + OpenAPI (documento JSON en /openapi/v1.json en Development).
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Base de datos SQL Server (cadena "VmtFabric" en appsettings.json).
var cadena = builder.Configuration.GetConnectionString("VmtFabric")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'VmtFabric' en appsettings.json.");
builder.Services.AddDbContext<VmtFabricDbContext>(o => o.UseSqlServer(cadena));

// CORS para la app Angular (orígenes configurables en appsettings.json > Cors:Origins).
var origenes = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:4200"];
builder.Services.AddCors(o => o.AddPolicy("Angular", p => p
    .WithOrigins(origenes)
    .AllowAnyHeader()
    .AllowAnyMethod()
    .WithExposedHeaders("X-Correlation-Id", "X-Tiempo-ms")));

builder.Services.AddTransient<ErrorHandlingMiddleware>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

// Orden: logging (mide todo) -> CORS (las respuestas de error también llevan cabeceras CORS) -> errores -> controladores.
app.UseLoggingPeticiones();
app.UseCors("Angular");
app.UseManejoErrores();

app.MapControllers();

// Comprobación rápida de la conexión a SQL Server: GET /health
app.MapGet("/health", async Task<IResult> (VmtFabricDbContext db, CancellationToken ct) =>
{
    try
    {
        var conectado = await db.Database.CanConnectAsync(ct);
        return conectado
            ? Results.Ok(new { estado = "ok", baseDeDatos = "VmtFabric" })
            : Results.Problem("No se pudo conectar a SQL Server. Revisa la cadena de conexión.", statusCode: 503);
    }
    catch (SqlException ex)
    {
        return Results.Problem($"No se pudo conectar a SQL Server: {ex.Message}", statusCode: 503);
    }
    catch (OperationCanceledException)
    {
        return Results.Problem("SQL Server no respondió dentro del tiempo esperado.", statusCode: 503);
    }
    catch (TimeoutException)
    {
        return Results.Problem("SQL Server excedió el tiempo de conexión.", statusCode: 503);
    }
});

app.Run();
