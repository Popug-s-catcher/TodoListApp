namespace TodoListApp.WebApp.WebApiModels;

public class TodoListWebApiModel : BaseWebApiModel
{
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int OwnerId { get; set; }

    public ICollection<TaskItemWebApiModel>? Tasks { get; set; }

    public ICollection<int>? SharedUsersIds { get; set; }
}
