namespace TodoListApp.WebApp.ViewModels;

public class TaskItemDetailedViewModel : BaseViewModel
{
    public int TodoListId { get; set; }

    public string? TodoListTitle { get; set; }

    public int? TodoListOwnerId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? Status { get; set; }

    public DateTime? DueDate { get; set; }

    public int AssignedUserId { get; set; }

    public UserViewModel? AssignedUser { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public ICollection<TagViewModel> Tags { get; set; } =
        [];

    public ICollection<CommentViewModel> Comments { get; set; } =
        [];
}
