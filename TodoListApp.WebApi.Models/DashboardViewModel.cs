namespace TodoListApp.WebApp.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    public string? CurrentView { get; set; }

    public string? SearchTerm { get; set; }

    public ICollection<TodoListViewModel>? TodoLists { get; set; }

    public ICollection<TaskItemViewModel>? AssignedTasks { get; set; }

    public ICollection<TagViewModel>? Tags { get; set; }
}
