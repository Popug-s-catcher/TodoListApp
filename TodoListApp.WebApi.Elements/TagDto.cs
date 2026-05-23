namespace TodoListApp.WebApi.Dto;

public class TagDto : Base
{
    public string? Name { get; set; }

    public ICollection<int> RelatedTasksIds { get; set; } =
        [];
}
