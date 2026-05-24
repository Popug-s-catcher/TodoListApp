namespace TodoListApp.WebApi.Dto;

public class TaskItemDto : Base
{
    public int TodoListId { get; set; }

    public string? TodoListTitle { get; set; }

    public int? TodoListOwnerId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? DueDate { get; set; }

    public int AssignedUserId { get; set; }

    public UserDto? AssignedUser { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public ICollection<TagDto> Tags { get; set; } =
        [];

    public ICollection<CommentDto> Comments { get; set; } =
        [];
}
