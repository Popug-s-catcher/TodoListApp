namespace TodoListApp.WebApi.Models;

public class TagModel : BaseModel
{
    public string? Name { get; set; }

    public ICollection<int>? RelatedTasksIds { get; set; }
}
