namespace TodoListApp.WebApi.Entities;

public class User : BaseEntity
{
    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public ICollection<User> SharedLists { get; set; } = [];

    public ICollection<TaskItem> AssignedTasks { get; set; } = [];

    public ICollection<Comment> Comments { get; set; } = [];
}
