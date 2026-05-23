namespace TodoListApp.WebApp.WebApiModels;

public class TagWebApiModel : BaseWebApiModel
{
    public string? Name { get; set; }

    public ICollection<int> RelatedTasksIds { get; set; } =
        [];
}
