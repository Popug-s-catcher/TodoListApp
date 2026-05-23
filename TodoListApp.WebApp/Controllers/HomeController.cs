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
        string? sortingField = null,
        string? searchCriterion = null,
        string? searchValue = null)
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

                IEnumerable<TaskItemDto> tasks;

                if (!string.IsNullOrEmpty(searchValue) && !string.IsNullOrEmpty(searchCriterion))
                {
                    var searchModel = new SearchDto();
                    switch (searchCriterion)
                    {
                        case "Title":
                            searchModel.Title = searchValue;
                            break;
                        case "CreatedAt":
                            if (DateTime.TryParse(searchValue, out var created))
                            {
                                searchModel.CreatedAt = created;
                            }

                            break;
                        case "DueDate":
                            if (DateTime.TryParse(searchValue, out var due))
                            {
                                searchModel.DueDate = due;
                            }

                            break;
                        default:
                            break;
                    }

                    tasks = await this.taskApiService.SearchAsync(UserId, searchModel);

                    if (!string.IsNullOrEmpty(statusFilter))
                    {
                        if (statusFilter.Equals(TaskStatusExtensions.Active, StringComparison.OrdinalIgnoreCase))
                        {
                            tasks = tasks.Where(t => t.Status != TaskStatusExtensions.Completed);
                        }
                        else if (statusFilter != "All")
                        {
                            tasks = tasks.Where(t => t.Status == statusFilter);
                        }
                    }

                    if (!string.IsNullOrEmpty(sortingField))
                    {
                        tasks = sortingField == "Title"
                            ? tasks.OrderBy(t => t.Title)
                            : sortingField == "DueDate"
                                ? tasks.OrderBy(t => t.DueDate)
                                : tasks.OrderBy(t => t.CreatedAt);
                    }
                    else
                    {
                        tasks = tasks.OrderBy(t => t.CreatedAt);
                    }
                }
                else
                {
                    // No search – use existing filter API
                    var filterDto = new FilterTaskDto { StatusFilter = statusFilter == "All" ? null : statusFilter, SortingField = sortingField };
                    tasks = await this.taskApiService.GetAllAssignedTasksFilteredAsync(UserId, filterDto);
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
