namespace TodoListApp.WebApi.WebApiModels;

public class TodoListWebApiModel : BaseWebApiModel
{
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int OwnerId { get; set; }

    public ICollection<int>? TasksIds { get; set; }

    public ICollection<int>? SharedUsersIds { get; set; }
}
