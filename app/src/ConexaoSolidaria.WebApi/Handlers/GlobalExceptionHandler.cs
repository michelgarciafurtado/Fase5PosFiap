using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ConexaoSolidaria.WebApi.Handlers;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, titulo) = exception switch
        {
            ConexaoSolidaria.Aplicacao.Excecoes.NaoEncontradoException => (StatusCodes.Status404NotFound, "Recurso não encontrado"),
            ConexaoSolidaria.Aplicacao.Excecoes.ConflitoException => (StatusCodes.Status409Conflict, "Conflito de dados"),
            ConexaoSolidaria.Aplicacao.Excecoes.ValidacaoException => (StatusCodes.Status400BadRequest, "Erro de validação"),
            ConexaoSolidaria.Dominio.Excecoes.RegraNegocioException => (StatusCodes.Status400BadRequest, "Erro de regra de negócio"),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno do servidor")
        };

        if(statusCode>= 500)
        {
            logger.LogError(exception, "Erro não mapeado: TraceId: {traceId}", httpContext.TraceIdentifier);
        }
        else
        {
            logger.LogWarning(exception, "Falha na requisição: {TipoErro} TraceId: {traceId}", exception.GetType().Name, httpContext.TraceIdentifier);
        }

        var detalhesErro = new ProblemDetails
        {
            Status = statusCode,
            Title = titulo,
            Detail = statusCode >= 500 ? "Erro interno do servidor" : exception.Message,
            Instance = httpContext.Request.Path
        };

        detalhesErro.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            detalhesErro,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}
