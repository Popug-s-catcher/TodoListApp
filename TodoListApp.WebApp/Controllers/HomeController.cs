using Mapster;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModels;

namespace TodoListApp.WebApp.Controllers;

public class HomeController(ITodoListApiService todoListService, ITaskApiService taskService, ITagApiService tagService)
    : Controller
{
    private readonly ITodoListApiService todoListService = todoListService;
    private readonly ITaskApiService taskService = taskService;
    private readonly ITagApiService tagService = tagService;

    public async Task<IActionResult> Index(string view = "TodoLists", string searchTerm = null!)
    {
        var model = new DashboardViewModel
        {
            CurrentView = view,
            SearchTerm = searchTerm,
        };

        switch (view)
        {
            case "TodoLists":
                var todoLists = await this.todoListService.GetAllAsync();
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    todoLists = todoLists.Where(t => t.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                                    (t.Description?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false));
                }

                model.TodoLists = todoLists.Adapt<List<TodoListViewModel>>();
                break;
            case "AssignedTasks":
                var tasks = await this.taskService.GetAssignedTasksAsync();
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    tasks = tasks.Where(t => t.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                            (t.Description?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false));
                }

                model.AssignedTasks = tasks.Adapt<List<TaskItemViewModel>>();
                break;
            case "Tags":
                var tags = await this.tagService.GetAllAsync();
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    tags = tags.Where(t => t.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
                }

                model.Tags = tags.Adapt<List<TagViewModel>>();
                break;
            default:
                break;
        }

        return this.View(model);
    }
}
