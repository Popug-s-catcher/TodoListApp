using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListApp.WebApi.Entities;

public class TodoList : BaseEntity
{
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    [ForeignKey("Owner")]
    public int OwnerId { get; set; }

    public User Owner { get; set; } = null!;

    public ICollection<TaskItem> Tasks { get; set; } =
        [];

    public ICollection<User> SharedUsers { get; set; } =
        [];
}
