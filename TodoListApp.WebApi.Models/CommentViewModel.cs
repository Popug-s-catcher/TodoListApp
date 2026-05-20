namespace TodoListApp.WebApp.ViewModels;

public class CommentViewModel : BaseViewModel
{
    public int TaskItemId { get; set; }

    public string? UserName { get; set; }

    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
