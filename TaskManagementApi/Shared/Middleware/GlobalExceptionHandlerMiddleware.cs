using System.Text.Json;

namespace TaskManagementApi.Shared.Middleware;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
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

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "Unhandled exception reached global handler.");

        // TODO: Map exception types to status codes and return a structured JSON payload.
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        int statusCode = StatusCodes.Status500InternalServerError;
        string message = "Something went wrong. Please contact system administration.";
        if (exception is ArgumentException)
        {
            statusCode = StatusCodes.Status400BadRequest;
            message = "Input is not valid";
        }

        if (exception is KeyNotFoundException)
        {
            statusCode = StatusCodes.Status404NotFound;
            message = "Task not Found.";
        }

        context.Response.StatusCode = statusCode;
        var error = new
        {
            StatusCode = statusCode,
            Message = message,
            Error = exception.Message,
        };
        return context.Response.WriteAsync(JsonSerializer.Serialize(error));
    }
}
