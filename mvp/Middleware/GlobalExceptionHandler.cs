using System.Net;
using System.Text.Json;
using mvp.Middleware.Common;
using mvp.Middleware.Exceptions;

namespace mvp.Middleware;

public class GlobalExceptionHandler
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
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
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var errorResponse = exception switch
        {
            CustomValidationException validationEx => new ErrorResponse
            {
                Message = validationEx.Message,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Errors = validationEx.Errors,
                TraceId = context.TraceIdentifier
            },
            ArgumentNullException => new ErrorResponse
            {
                Message = "Bad Request",
                StatusCode = (int)HttpStatusCode.BadRequest,
                Details = exception.Message,
                TraceId = context.TraceIdentifier
            },
            ArgumentException => new ErrorResponse
            {
                Message = "Bad Request",
                StatusCode = (int)HttpStatusCode.BadRequest,
                Details = exception.Message,
                TraceId = context.TraceIdentifier
            },
            UnauthorizedAccessException => new ErrorResponse
            {
                Message = "Unauthorized",
                StatusCode = (int)HttpStatusCode.Unauthorized,
                TraceId = context.TraceIdentifier
            },
            KeyNotFoundException => new ErrorResponse
            {
                Message = "Not Found",
                StatusCode = (int)HttpStatusCode.NotFound,
                Details = exception.Message,
                TraceId = context.TraceIdentifier
            },
            _ => new ErrorResponse
            {
                Message = "Internal Server Error",
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Details = "An unexpected error occurred. Please try again later.",
                TraceId = context.TraceIdentifier
            }
        };

        context.Response.StatusCode = errorResponse.StatusCode;

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        var jsonResponse = JsonSerializer.Serialize(errorResponse, jsonOptions);
        await context.Response.WriteAsync(jsonResponse);
    }
}