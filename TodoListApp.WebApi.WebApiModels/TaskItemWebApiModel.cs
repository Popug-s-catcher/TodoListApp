namespace TodoListApp.WebApp.WebApiModels;

public class TaskItemWebApiModel : BaseWebApiModel
{
    public int TodoListId { get; set; }

    public string? TodoListTitle { get; set; }

    public int? TodoListOwnerId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? DueDate { get; set; }

    public int AssignedUserId { get; set; }

    public UserWebApiModel? AssignedUser { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public ICollection<TagWebApiModel> Tags { get; set; } =
        [];

    public ICollection<CommentWebApiModel> Comments { get; set; } =
        [];
}
