namespace TodoListApp.WebApi.Entities;

public class Tag : BaseEntity
{
    public string Name { get; set; } = null!;

    public string? Color { get; set; }
}
