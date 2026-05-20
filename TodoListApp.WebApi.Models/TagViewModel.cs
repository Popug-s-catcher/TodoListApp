namespace TodoListApp.WebApp.ViewModels;

public class TagViewModel : BaseViewModel
{
    public string? Name { get; set; }

    public ICollection<int>? RelatedTasksIds { get; set; }
}
