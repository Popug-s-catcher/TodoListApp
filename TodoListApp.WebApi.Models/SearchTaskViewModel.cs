namespace TodoListApp.WebApp.ViewModels;

public class SearchTaskViewModel
{
    public string? Title { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? DueDate { get; set; }

    public List<TaskItemViewModel> Results { get; set; } =
        [];
}
