using System.Diagnostics;
using System.Security.Claims;

namespace ConexaoSolidaria.WebApi.Middlewares;

public sealed class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var inicio = Stopwatch.GetTimestamp();

        await next(context);

        var tempoExecucao = Stopwatch.GetElapsedTime(inicio);

        var statusCode = context.Response.StatusCode;

        var usuarioId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? context.User.FindFirst("sub")?.Value ?? "Usuário não autenticado";

        var traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;

        var endpoint = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText ?? "Endpoint não encontrado";

        var nivelLog = statusCode switch
        {
            >= 500 => LogLevel.Error,
            >= 400 => LogLevel.Warning,
            _ => LogLevel.Information
        };

        logger.Log(
            nivelLog,
            "HTTP {Metodo} {Endpoint} respondeu {StatusCode} " +
            "em {TempoExecucaoMs} ms | Usuario: {UsuarioId} " +
            "| TraceId: {TraceId}",
            context.Request.Method,
            endpoint,
            statusCode,
            Math.Round(tempoExecucao.TotalMilliseconds, 2),
            usuarioId,
            traceId);
    }
}
