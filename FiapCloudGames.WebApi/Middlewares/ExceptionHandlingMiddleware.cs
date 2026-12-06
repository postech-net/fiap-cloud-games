using FiapCloudGames.Domain.Exceptions;
using System.Net;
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

        var (statusCode, message) = exception switch
        {
            BusinessException => (
                HttpStatusCode.BadRequest,
                exception.Message
            ),

            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                exception.Message
            ),

            ConflictException => (
                HttpStatusCode.Conflict,
                exception.Message
            ),

            NotFoundException => (
                HttpStatusCode.NotFound,
                exception.Message
            ),

            _ => (
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred."
            )
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new GenerateStatusCode((int)statusCode, message);

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response)
        );
    }

    public record GenerateStatusCode(int StatusCode, string Message)
    { }
}
