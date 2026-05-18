namespace TodoListApp.WebApi.Entities;

public class TaskItem : BaseEntity
{
    public int TodoListId { get; set; }

    public TodoList TodoList { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public TaskStatus Status { get; set; }

    public DateTime? DueDate { get; set; }

    public int AssignedUserId { get; set; }

    public User? AssignedUser { get; set; }

    // ???
    public int CreatedById { get; set; }

    public User CreatedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public ICollection<Tag> Tags { get; set; } = [];

    public ICollection<Comment> Comments { get; set; } = [];
}
