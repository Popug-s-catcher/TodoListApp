namespace TodoListApp.WebApp.Services.Validation;

public class TodoListApiException : Exception
{
    public TodoListApiException()
    {
    }

    public TodoListApiException(string message)
        : base(message)
    {
    }

    public TodoListApiException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public TodoListApiException(string message, int statusCode)
        : base(message)
    {
        this.StatusCode = statusCode;
    }

    public TodoListApiException(string message, int statusCode, Exception innerException)
        : base(message, innerException)
    {
        this.StatusCode = statusCode;
    }

    public int StatusCode { get; }
}
