namespace mvp.Middleware.Common;

public class ErrorResponse
{
    public string Message { get; set; } = string.Empty;
    public string? Details { get; set; }
    public int StatusCode { get; set; }
    public string? TraceId { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public List<string>? Errors { get; set; }

    public ErrorResponse()
    {
    }

    public ErrorResponse(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }

    public ErrorResponse(string message, int statusCode, string? details) : this(message, statusCode)
    {
        Details = details;
    }

    public ErrorResponse(string message, int statusCode, List<string> errors) : this(message, statusCode)
    {
        Errors = errors;
    }
}