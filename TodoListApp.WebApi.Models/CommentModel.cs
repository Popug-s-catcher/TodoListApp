namespace TodoListApp.WebApp.ViewModels;

public class CommentModel : BaseModel
{
    public int TaskItemId { get; set; }

    public int UserId { get; set; }

    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
