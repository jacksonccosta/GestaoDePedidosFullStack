using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Pedidos.Application.Common.Exceptions;
using Pedidos.Domain.Exceptions;

namespace Pedidos.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await TratarExcecaoAsync(context, exception);
        }
    }

    private async Task TratarExcecaoAsync(HttpContext context, Exception exception)
    {
        var problema = exception switch
        {
            ValidationException validationException => CriarProblemaDeValidacao(validationException),
            NotFoundException notFoundException => CriarProblema(
                StatusCodes.Status404NotFound,
                "Recurso não encontrado",
                notFoundException.Message),
            DomainException domainException => CriarProblema(
                StatusCodes.Status422UnprocessableEntity,
                "Regra de negócio violada",
                domainException.Message),
            _ => CriarProblema(
                StatusCodes.Status500InternalServerError,
                "Erro interno do servidor",
                _environment.IsDevelopment()
                    ? exception.Message
                    : "Ocorreu um erro inesperado ao processar a requisição."),
        };

        if (problema.Status == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Erro não tratado ao processar {Metodo} {Caminho}", context.Request.Method, context.Request.Path);
        }

        problema.Extensions["traceId"] = context.TraceIdentifier;

        context.Response.Clear();
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = problema.Status ?? StatusCodes.Status500InternalServerError;

        await context.Response.WriteAsJsonAsync(problema, problema.GetType());
    }

    private static ProblemDetails CriarProblema(int status, string titulo, string detalhe)
    {
        return new ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = detalhe,
            Type = $"https://httpstatuses.io/{status}",
        };
    }

    private static ValidationProblemDetails CriarProblemaDeValidacao(ValidationException exception)
    {
        var erros = exception.Errors
            .GroupBy(falha => falha.PropertyName)
            .ToDictionary(
                grupo => grupo.Key,
                grupo => grupo.Select(falha => falha.ErrorMessage).Distinct().ToArray());

        return new ValidationProblemDetails(erros)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Um ou mais erros de validação ocorreram.",
            Type = "https://httpstatuses.io/400",
        };
    }
}
