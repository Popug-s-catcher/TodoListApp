namespace TodoListApp.WebApi.Entities;

public class Tag : BaseEntity
{
    public string? Name { get; set; }

    public ICollection<TaskItem> RelatedTasks { get; set; } =
        [];
}
