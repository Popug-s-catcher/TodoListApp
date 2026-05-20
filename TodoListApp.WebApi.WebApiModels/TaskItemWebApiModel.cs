namespace TodoListApp.WebApp.WebApiModels;

public class TaskItemWebApiModel : BaseWebApiModel
{
    public int TodoListId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? Status { get; set; }

    public DateTime? DueDate { get; set; }

    public int AssignedUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public ICollection<int>? TagsIds { get; set; }

    public ICollection<int>? CommentsIds { get; set; }
}
