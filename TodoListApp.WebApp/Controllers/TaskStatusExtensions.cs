namespace TodoListApp.WebApp.Controllers;

public static partial class TaskStatusExtensions
{
    #region StatusFilter
    public static readonly string Completed = "Completed";
    public static readonly string NotStarted = "Not Started";
    public static readonly string InProgress = "In Progress";
    public static readonly string Active = "Active";
    #endregion
    #region OrderingField
    public static readonly string Title = "Title";
    public static readonly string DueDate = "DueDate";
    #endregion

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
