using System.Net;
using System.Text.Json;
using EnergyMonitor.Application.Exceptions;

namespace EnergyMonitor.Api.Middlewares;

/// <summary>
/// Middleware global de tratamento de exceções. Converte erros de negócio
/// e erros inesperados em respostas padronizadas (ProblemDetails-like),
/// evitando vazar stack traces para o cliente.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        object payload;

        switch (exception)
        {
            case NotFoundException notFoundEx:
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                payload = new { status = 404, title = "Recurso não encontrado.", detail = notFoundEx.Message };
                break;

            case AppValidationException validationEx:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                payload = new { status = 400, title = "Erro de validação.", errors = validationEx.Errors };
                break;

            case UnauthorizedAppException unauthorizedEx:
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                payload = new { status = 401, title = "Não autorizado.", detail = unauthorizedEx.Message };
                break;

            default:
                _logger.LogError(exception, "Erro não tratado ao processar a requisição {Path}", context.Request.Path);
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                payload = new
                {
                    status = 500,
                    title = "Ocorreu um erro interno inesperado.",
                    detail = "Tente novamente mais tarde ou contate o suporte."
                };
                break;
        }

        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
