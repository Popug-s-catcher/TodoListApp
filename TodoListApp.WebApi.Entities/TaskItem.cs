using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListApp.WebApi.Entities;

public class TaskItem : BaseEntity
{
    [ForeignKey("TodoList")]
    public int TodoListId { get; set; }

    public TodoList TodoList { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? DueDate { get; set; }

    [ForeignKey("AssignedUser")]
    public int AssignedUserId { get; set; }

    public User? AssignedUser { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public ICollection<Tag> Tags { get; set; } =
        [];

    public ICollection<Comment> Comments { get; set; } =
        [];
}
