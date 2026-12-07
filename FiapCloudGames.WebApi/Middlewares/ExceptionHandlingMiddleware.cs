using FiapCloudGames.Domain.Exceptions;
using System.Text.Json;

namespace FiapCloudGames.WebApi.Middlewares;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "An unhandled exception occurred while processing the request."
            );

            await HandleExceptionAsync(context, exception);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        context.Response.ContentType = "application/json";

            var (statusCode, code, message) = exception switch
        {
                ValidationException => (
                    StatusCodes.Status400BadRequest,
                    "validation_error",
                    exception.Message
                ),

            BusinessException => (
                    StatusCodes.Status400BadRequest,
                    "business_rule",
                exception.Message
            ),

                UnauthorizedException => (
                    StatusCodes.Status401Unauthorized,
                    "unauthorized",
                exception.Message
            ),

            ConflictException => (
                    StatusCodes.Status409Conflict,
                    "conflict",
                exception.Message
            ),

            NotFoundException => (
                    StatusCodes.Status404NotFound,
                    "not_found",
                exception.Message
            ),

            _ => (
                    StatusCodes.Status500InternalServerError,
                    "internal_error",
                    "Ocorreu um erro interno inesperado."
            )
        };

            context.Response.StatusCode = statusCode;

            var response = new ErrorResponse(statusCode, code, message);

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response)
        );
    }

    public sealed record ErrorResponse(int StatusCode, string Code, string Message);
}
