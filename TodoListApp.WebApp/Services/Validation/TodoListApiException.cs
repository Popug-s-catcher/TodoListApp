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

    public TodoListApiException(string message, int statusCode = 500, Exception? innerException = null)
        : base(message, innerException)
    {
        this.StatusCode = statusCode;
    }

    public int StatusCode { get; }
}
