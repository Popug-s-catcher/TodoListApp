namespace TodoListApp.WebApi.Entities;

public class TodoList : BaseEntity
{
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int OwnerId { get; set; }

    public User Owner { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = [];

    public ICollection<User>? SharedUsers { get; set; } = [];
}
