namespace mvp.Middleware.Exceptions;

public class CustomValidationException : Exception
{
    public List<string> Errors { get; }

    public CustomValidationException() : base("One or more validation errors occurred.")
    {
        Errors = new List<string>();
    }

    public CustomValidationException(string message) : base(message)
    {
        Errors = new List<string> { message };
    }

    public CustomValidationException(IEnumerable<string> errors) : base("One or more validation errors occurred.")
    {
        Errors = errors.ToList();
    }

    public CustomValidationException(string message, Exception innerException) : base(message, innerException)
    {
        Errors = new List<string> { message };
    }
}