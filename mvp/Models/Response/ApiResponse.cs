namespace mvp.Models.Response;

public abstract class BaseResponse
{
    public bool Success { get; set; } = true;
    public string? Message { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

    }
}

public class ApiResponse<T> : BaseResponse
{
    public T? Data { get; set; }

    public ApiResponse()
    {
    }

    public ApiResponse(T data)
    {
        Data = data;
    }

    public ApiResponse(T data, string message) : this(data)
    {
        Message = message;
    }

    public static ApiResponse<T> SuccessResponse(T data, string? message = null)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Message = message
        };
    }

    public static ApiResponse<T> ErrorResponse(string message)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message
        };
    }
}

public class UserResponse
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime CreatedAt { get; set; }
}