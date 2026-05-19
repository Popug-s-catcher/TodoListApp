namespace TodoListApp.WebApi.WebApiModels;

public class UserWebApiModel : BaseWebApiModel
{
    public string Name { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public string Login { get; set; } = null!;

    public ICollection<int>? SharedListsIds { get; set; }

    public ICollection<int>? AssignedTasksIds { get; set; }

    public ICollection<int>? CommentsIds { get; set; }
}
