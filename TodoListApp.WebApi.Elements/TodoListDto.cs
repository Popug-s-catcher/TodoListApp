namespace TodoListApp.WebApi.Dto;

public class TodoListDto : Base
{
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int OwnerId { get; set; }

    public ICollection<TaskItemDto> Tasks { get; set; } =
        [];

    public ICollection<int>? SharedUsersIds { get; set; }
}
