using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.ViewModels;

public class TodoListDetailedViewModel : BaseViewModel
{
    [Required(ErrorMessage = "Please enter a to-do list title")]
    public string Title { get; set; } = null!;

    [Required(ErrorMessage = "Please enter a to-do list title")]
    public string? Description { get; set; }

    public int OwnerId { get; set; }

    public ICollection<TaskItemViewModel> Tasks { get; set; } =
        [];
}
