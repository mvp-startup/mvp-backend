namespace mvp.Utilities.Settings;

public class AppSettings
{
    public string ApplicationName { get; set; } = string.Empty;
    public string Version { get; set; } = "1.0.0";
    public string Environment { get; set; } = string.Empty;
    public bool EnableDetailedErrors { get; set; } = false;
    public int DefaultPageSize { get; set; } = 10;
    public int MaxPageSize { get; set; } = 100;
    public AuthSettings Authentication { get; set; } = new();
    public ExternalServices ExternalServices { get; set; } = new();
}

public class AuthSettings
{
    public string JwtSecretKey { get; set; } = string.Empty;
    public string JwtIssuer { get; set; } = string.Empty;
    public string JwtAudience { get; set; } = string.Empty;
    public int JwtExpirationMinutes { get; set; } = 60;
    public int RefreshTokenExpirationDays { get; set; } = 7;
}

public class ExternalServices
{
    public string BaseUrl { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
    public Dictionary<string, string> ApiKeys { get; set; } = new();
}

public class DatabaseSettings
{
    public string DefaultConnection { get; set; } = string.Empty;
    public int CommandTimeoutSeconds { get; set; } = 30;
    public bool EnableSensitiveDataLogging { get; set; } = false;
    public bool EnableRetryOnFailure { get; set; } = true;
    public int MaxRetryCount { get; set; } = 3;
}

public class LoggingSettings
{
    public LogLevel LogLevel { get; set; } = new();
    public bool IncludeScopes { get; set; } = true;
    public FileLogging File { get; set; } = new();
}

public class FileLogging
{
    public bool Enabled { get; set; } = false;
    public string Path { get; set; } = "logs/";
    public string FileName { get; set; } = "application-.log";
    public int MaxFileSizeBytes { get; set; } = 10485760; // 10MB
    public int MaxRollingFiles { get; set; } = 5;
}