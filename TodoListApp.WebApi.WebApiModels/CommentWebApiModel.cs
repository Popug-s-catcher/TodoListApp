namespace TodoListApp.WebApi.WebApiModels;

public class CommentWebApiModel : BaseWebApiModel
{
    public int TaskItemId { get; set; }

    public int UserId { get; set; }

    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
