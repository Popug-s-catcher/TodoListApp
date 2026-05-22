namespace TodoListApp.WebApi.Entities;

public class User : BaseEntity
{
    public string Name { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public string Login { get; set; } = null!;

    public ICollection<TodoList> SharedLists { get; set; } =
        [];

    public ICollection<TaskItem> AssignedTasks { get; set; } =
        [];

    public ICollection<Comment> Comments { get; set; } =
        [];
}
