namespace VmtFabricApi.Middlewares;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseLoggingPeticiones(this IApplicationBuilder app) =>
        app.UseMiddleware<LoggingMiddleware>();

    public static IApplicationBuilder UseManejoErrores(this IApplicationBuilder app) =>
        app.UseMiddleware<ErrorHandlingMiddleware>();
}
