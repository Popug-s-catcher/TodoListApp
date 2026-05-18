using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListApp.WebApi.Entities;

public class Comment : BaseEntity
{
    [ForeignKey("TaskItem")]
    public int TaskItemId { get; set; }

    public TaskItem TaskItem { get; set; } = null!;

    [ForeignKey("User")]
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
