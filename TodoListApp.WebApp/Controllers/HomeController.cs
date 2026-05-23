using Mapster;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModels;

namespace TodoListApp.WebApp.Controllers;

[Route("/")]
[Route("Home")]
public class HomeController(ITodoListApiService todoListApiService, ITaskItemApiService taskService, ITagApiService tagService)
    : Controller
{
    // TODO temporal solution
    public static readonly int UserId = 2;
    private readonly ITodoListApiService todoListApiService = todoListApiService;
    private readonly ITaskItemApiService taskApiService = taskService;
    private readonly ITagApiService tagApiService = tagService;

    [Route("")]
    [Route("Index")]
    public async Task<IActionResult> Index(
        string view = "TodoLists",
        string searchTerm = null!,
        string? statusFilter = null,
        string? sortingField = null)
    {
        var model = new DashboardViewModel
        {
            CurrentView = view,
            SearchTerm = searchTerm,
        };

        switch (view)
        {
            case "TodoLists":
                var todoLists = await this.todoListApiService.GetAllUserListAsync(UserId);
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    todoLists = todoLists.Where(t => t.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                                    (t.Description?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false));
                }

                model.TodoLists = todoLists.Adapt<List<TodoListViewModel>>();
                break;
            case "AssignedTasks":
                if (string.IsNullOrEmpty(statusFilter))
                {
                    statusFilter = TaskStatusExtensions.Active;
                }

                var filterStatus = statusFilter == "All" ? null : statusFilter;

                // TODO HARDCODE
                var filterDto = new FilterTaskDto
                {
                    StatusFilter = filterStatus,
                    SortingField = sortingField
                };

                var tasks = await this.taskApiService.GetAllAssignedTasksFilteredAsync(UserId, filterDto);
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    tasks = tasks.Where(t => t.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                            (t.Description?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false));
                }

                model.AssignedTasks = tasks.Adapt<List<TaskItemViewModel>>();
                break;
            case "Tags":
                var tags = await this.tagApiService.GetAllAsync();
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    tags = tags.Where(t => t.Name!.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
                }

                model.Tags = tags.Adapt<List<TagViewModel>>();
                break;
            default:
                break;
        }

        this.ViewBag.CurrentStatusFilter = statusFilter;
        this.ViewBag.CurrentSortingField = sortingField;

        return this.View(model);
    }
}
