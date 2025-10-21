namespace mvp.Middleware.Common;

public class LogMessage
{
    public string Level { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? Category { get; set; }
    public string? TraceId { get; set; }
    public string? UserId { get; set; }
    public Dictionary<string, object>? Properties { get; set; }
    public string? Exception { get; set; }

    public LogMessage()
    {
    }

    public LogMessage(string level, string message)
    {
        Level = level;
        Message = message;
    }

    public LogMessage(string level, string message, string category) : this(level, message)
    {
        Category = category;
    }

    public void AddProperty(string key, object value)
    {
        Properties ??= new Dictionary<string, object>();
        Properties[key] = value;
    }
}