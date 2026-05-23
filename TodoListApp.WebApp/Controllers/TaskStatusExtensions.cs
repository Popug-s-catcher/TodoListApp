namespace TodoListApp.WebApp.Controllers;

public static partial class TaskStatusExtensions
{
    public static string ToDisplayString(this TaskStatus status)
    {
        return status switch
        {
            TaskStatus.NotStarted => "Not Started",
            TaskStatus.InProgress => "In Progress",
            TaskStatus.Completed => "Completed",
            _ => status.ToString()
        };
    }
}

public enum TaskStatus
{
    NotStarted = 1,
    InProgress = 2,
    Completed = 3,
}
