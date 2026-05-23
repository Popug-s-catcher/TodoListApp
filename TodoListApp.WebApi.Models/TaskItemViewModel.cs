namespace TodoListApp.WebApp.ViewModels;

public class TaskItemViewModel : BaseViewModel
{
    public int TodoListId { get; set; }

    public string? TodoListTitle { get; set; }

    public string Title { get; set; } = null!;

    public string? Status { get; set; }

    public DateTime? DueDate { get; set; }

    public int AssignedUserId { get; set; }
}
