namespace TodoListApp.WebApp.ViewModels;

public class TagDetailsViewModel
{
    public TagViewModel Tag { get; set; } = null!;

    public List<TaskItemViewModel> Tasks { get; set; } =
        [];
}
