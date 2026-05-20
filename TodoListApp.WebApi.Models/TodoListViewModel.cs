using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.ViewModels;

public class TodoListViewModel : BaseViewModel
{
    [Required(ErrorMessage = "Please enter a to-do list title")]
    public string Title { get; set; } = null!;

    [Required(ErrorMessage = "Please enter a to-do list title")]
    public string? Description { get; set; }

    public int OwnerId { get; set; }

    public ICollection<int>? TasksIds { get; set; }

    public ICollection<int>? SharedUsersIds { get; set; }
}
